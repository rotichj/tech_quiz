using System.Net.Http.Json;
using System.Text.Json;
using DatabaseSyncWorker.Models;
using Microsoft.Extensions.Logging;
using TechnicalQuestions.Domain.Entities;
using TechnicalQuestions.Domain.Enums;
using TechnicalQuestions.Domain.Interfaces;

namespace DatabaseSyncWorker.Services
{
    /// <summary>
    /// Pulls users from JSONPlaceholder and upserts them into the Customers table, reusing
    /// TechnicalQuestions.DataAccess's <see cref="ICustomerRepository"/> exactly as the API does —
    /// no separate data-access path for this worker.
    ///
    /// Customers are matched by email (already unique in the schema). Fields the source API
    /// doesn't provide (Country, Gender) are only set on first insert and are never overwritten
    /// on later syncs, so manual corrections in the app survive a re-sync.
    /// </summary>
    public sealed class CustomerSyncService(
        HttpClient httpClient,
        ICustomerRepository customerRepository,
        ILogger<CustomerSyncService> logger) : ICustomerSyncService
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public async Task<CustomerSyncResult> SyncAsync(CancellationToken cancellationToken = default)
        {
            List<JsonPlaceholderUser> users;
            try
            {
                users = await httpClient.GetFromJsonAsync<List<JsonPlaceholderUser>>(
                    "users", JsonOptions, cancellationToken) ?? [];
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to fetch users from JSONPlaceholder.");
                return new CustomerSyncResult(0, 0, 0, 0);
            }

            logger.LogInformation("Fetched {Count} users from JSONPlaceholder.", users.Count);

            var created = 0;
            var updated = 0;
            var failed = 0;

            foreach (var user in users)
            {
                if (string.IsNullOrWhiteSpace(user.Email))
                {
                    failed++;
                    logger.LogWarning("Skipping external user {UserId} ({Name}): no email.", user.Id, user.Name);
                    continue;
                }

                try
                {
                    if (await UpsertCustomerAsync(user, cancellationToken))
                    {
                        created++;
                    }
                    else
                    {
                        updated++;
                    }
                }
                catch (Exception ex)
                {
                    failed++;
                    logger.LogError(ex, "Failed to sync external user {UserId} ({Email}).", user.Id, user.Email);
                }
            }

            var result = new CustomerSyncResult(users.Count, created, updated, failed);
            logger.LogInformation(
                "Customer sync complete: {Created} created, {Updated} updated, {Failed} failed (of {Total} fetched).",
                result.Created, result.Updated, result.Failed, result.TotalFetched);

            return result;
        }

        /// <returns>true if a new customer was created, false if an existing one was updated.</returns>
        private async Task<bool> UpsertCustomerAsync(JsonPlaceholderUser user, CancellationToken cancellationToken)
        {
            var (firstName, middleName) = SplitName(user.Name);
            var address = FormatAddress(user.Address);
            var email = user.Email.Trim();

            var existing = await customerRepository.GetByEmailAsync(email, cancellationToken);

            if (existing is null)
            {
                var entity = new CustomerEntityModel
                {
                    FirstName = firstName,
                    MiddleName = middleName,
                    Email = email,
                    // JSONPlaceholder has no country field. Its sample addresses use US-style
                    // zip codes (e.g. "92998-3874"), so "USA" is used as a documented default —
                    // this only applies on first insert; it's never overwritten on re-sync.
                    Country = "USA",
                    Phone = string.IsNullOrWhiteSpace(user.Phone) ? "N/A" : user.Phone.Trim(),
                    // The source data has no gender field either; Other is the neutral default.
                    Gender = Gender.Other,
                    Address = address,
                };

                await customerRepository.AddAsync(entity, cancellationToken);
                return true;
            }

            // Only refresh fields that actually come from the source system.
            existing.FirstName = firstName;
            existing.MiddleName = middleName;
            if (!string.IsNullOrWhiteSpace(user.Phone))
            {
                existing.Phone = user.Phone.Trim();
            }
            if (address is not null)
            {
                existing.Address = address;
            }

            await customerRepository.UpdateAsync(existing, cancellationToken);
            return false;
        }

        private static (string FirstName, string? MiddleName) SplitName(string fullName)
        {
            var parts = fullName.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length switch
            {
                0 => ("Unknown", null),
                1 => (parts[0], null),
                _ => (parts[0], parts[1]),
            };
        }

        private static string? FormatAddress(JsonPlaceholderAddress? address)
        {
            if (address is null)
            {
                return null;
            }

            var parts = new[] { address.Street, address.Suite, address.City, address.Zipcode }
                .Where(part => !string.IsNullOrWhiteSpace(part));

            var formatted = string.Join(", ", parts);
            return string.IsNullOrWhiteSpace(formatted) ? null : formatted;
        }
    }
}

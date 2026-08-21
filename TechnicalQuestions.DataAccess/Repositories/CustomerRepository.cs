using Microsoft.EntityFrameworkCore;
using TechnicalQuestions.DataAccess.Data;
using TechnicalQuestions.Domain.Entities;
using TechnicalQuestions.Domain.Interfaces;

namespace TechnicalQuestions.DataAccess.Repositories
{
    public sealed class CustomerRepository(ApplicationDbContext context) : ICustomerRepository
    {
        public async Task<CustomerEntityModel> AddAsync(CustomerEntityModel customer, CancellationToken cancellationToken = default)
        {
            await context.Customers.AddAsync(customer, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            return customer;
        }

        public Task<CustomerEntityModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return context.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public Task<CustomerEntityModel?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            var normalized = email.Trim().ToLower();
            return context.Customers.FirstOrDefaultAsync(c => c.Email.ToLower() == normalized, cancellationToken);
        }

        public async Task<(IReadOnlyList<CustomerEntityModel> Items, int TotalCount)> GetPagedAsync(
            int pageNumber, int pageSize, string? searchTerm, CancellationToken cancellationToken = default)
        {
            var query = context.Customers.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(c =>
                    EF.Functions.Like(c.FirstName, $"%{term}%") ||
                    (c.MiddleName != null && EF.Functions.Like(c.MiddleName, $"%{term}%")) ||
                    EF.Functions.Like(c.Email, $"%{term}%") ||
                    EF.Functions.Like(c.Phone, $"%{term}%") ||
                    EF.Functions.Like(c.Country, $"%{term}%"));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(c => c.FirstName)
                .ThenBy(c => c.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task UpdateAsync(CustomerEntityModel customer, CancellationToken cancellationToken = default)
        {
            context.Customers.Update(customer);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task SoftDeleteAsync(CustomerEntityModel customer, CancellationToken cancellationToken = default)
        {
            customer.IsDeleted = true;
            customer.DeletedAt = DateTime.UtcNow;
            customer.DeletedBy = "System"; // Replace with actual authenticated user

            context.Customers.Update(customer);
            await context.SaveChangesAsync(cancellationToken);
        }

        public Task<bool> EmailExistsAsync(string email, int? excludeCustomerId = null, CancellationToken cancellationToken = default)
        {
            var normalized = email.Trim().ToLower();
            var query = context.Customers.Where(c => c.Email.ToLower() == normalized);

            if (excludeCustomerId.HasValue)
            {
                query = query.Where(c => c.Id != excludeCustomerId.Value);
            }

            return query.AnyAsync(cancellationToken);
        }
    }
}

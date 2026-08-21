using TechnicalQuestions.Domain.Entities;

namespace TechnicalQuestions.Domain.Interfaces
{
    /// <summary>
    /// Data-access contract for customers. Implementations are expected to transparently
    /// exclude soft-deleted rows from every read (e.g. via an EF Core global query filter).
    /// </summary>
    public interface ICustomerRepository
    {
        Task<CustomerEntityModel> AddAsync(CustomerEntityModel customer, CancellationToken cancellationToken = default);

        Task<CustomerEntityModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>Case-insensitive lookup by email, used for upsert-style sync jobs.</summary>
        Task<CustomerEntityModel?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns a page of customers, optionally filtered by a case-insensitive search term
        /// matched against name, email, phone and country.
        /// </summary>
        Task<(IReadOnlyList<CustomerEntityModel> Items, int TotalCount)> GetPagedAsync(
            int pageNumber, int pageSize, string? searchTerm, CancellationToken cancellationToken = default);

        Task UpdateAsync(CustomerEntityModel customer, CancellationToken cancellationToken = default);

        /// <summary>Marks the customer as deleted without removing the row (soft delete).</summary>
        Task SoftDeleteAsync(CustomerEntityModel customer, CancellationToken cancellationToken = default);

        Task<bool> EmailExistsAsync(string email, int? excludeCustomerId = null, CancellationToken cancellationToken = default);
    }
}

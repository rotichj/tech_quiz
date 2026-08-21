using TechnicalQuestions.Application.Common;
using TechnicalQuestions.Application.DTOs.Customers;

namespace TechnicalQuestions.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<PagedResult<CustomerDto>> GetCustomersAsync(CustomerQueryParameters queryParameters, CancellationToken cancellationToken = default);

        /// <exception cref="Exceptions.NotFoundException">No customer exists with the given id.</exception>
        Task<CustomerDto> GetCustomerByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <exception cref="Exceptions.ConflictException">A customer with the same email already exists.</exception>
        Task<CustomerDto> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default);

        /// <exception cref="Exceptions.NotFoundException">No customer exists with the given id.</exception>
        /// <exception cref="Exceptions.ConflictException">Another customer already uses the given email.</exception>
        Task<CustomerDto> UpdateCustomerAsync(int id, UpdateCustomerRequest request, CancellationToken cancellationToken = default);

        /// <exception cref="Exceptions.NotFoundException">No customer exists with the given id.</exception>
        Task DeleteCustomerAsync(int id, CancellationToken cancellationToken = default);
    }
}

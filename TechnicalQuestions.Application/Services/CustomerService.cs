using TechnicalQuestions.Application.Common;
using TechnicalQuestions.Application.DTOs.Customers;
using TechnicalQuestions.Application.Exceptions;
using TechnicalQuestions.Application.Interfaces;
using TechnicalQuestions.Application.Mapping;
using TechnicalQuestions.Domain.Interfaces;

namespace TechnicalQuestions.Application.Services
{
    public sealed class CustomerService(ICustomerRepository customerRepository) : ICustomerService
    {
        public async Task<PagedResult<CustomerDto>> GetCustomersAsync(CustomerQueryParameters queryParameters, CancellationToken cancellationToken = default)
        {
            var (items, totalCount) = await customerRepository.GetPagedAsync(
                queryParameters.PageNumber, queryParameters.PageSize, queryParameters.Search, cancellationToken);

            return new PagedResult<CustomerDto>
            {
                Items = items.Select(c => c.ToDto()).ToList(),
                PageNumber = queryParameters.PageNumber,
                PageSize = queryParameters.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<CustomerDto> GetCustomerByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var customer = await customerRepository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Customer with id {id} was not found.");

            return customer.ToDto();
        }

        public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default)
        {
            if (await customerRepository.EmailExistsAsync(request.Email, cancellationToken: cancellationToken))
            {
                throw new ConflictException($"A customer with email '{request.Email}' already exists.");
            }

            var entity = request.ToEntity();
            var created = await customerRepository.AddAsync(entity, cancellationToken);
            return created.ToDto();
        }

        public async Task<CustomerDto> UpdateCustomerAsync(int id, UpdateCustomerRequest request, CancellationToken cancellationToken = default)
        {
            var customer = await customerRepository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Customer with id {id} was not found.");

            if (await customerRepository.EmailExistsAsync(request.Email, id, cancellationToken))
            {
                throw new ConflictException($"A customer with email '{request.Email}' already exists.");
            }

            customer.ApplyUpdate(request);
            await customerRepository.UpdateAsync(customer, cancellationToken);
            return customer.ToDto();
        }

        public async Task DeleteCustomerAsync(int id, CancellationToken cancellationToken = default)
        {
            var customer = await customerRepository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Customer with id {id} was not found.");

            await customerRepository.SoftDeleteAsync(customer, cancellationToken);
        }
    }
}

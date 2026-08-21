using TechnicalQuestions.Application.DTOs.Customers;
using TechnicalQuestions.Domain.Entities;

namespace TechnicalQuestions.Application.Mapping
{
    public static class CustomerMappingExtensions
    {
        public static CustomerDto ToDto(this CustomerEntityModel entity) => new()
        {
            Id = entity.Id,
            FirstName = entity.FirstName,
            MiddleName = entity.MiddleName,
            Email = entity.Email,
            Country = entity.Country,
            Phone = entity.Phone,
            Gender = entity.Gender,
            Address = entity.Address,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };

        public static CustomerEntityModel ToEntity(this CreateCustomerRequest request) => new()
        {
            FirstName = request.FirstName.Trim(),
            MiddleName = string.IsNullOrWhiteSpace(request.MiddleName) ? null : request.MiddleName.Trim(),
            Email = request.Email.Trim(),
            Country = request.Country.Trim(),
            Phone = request.Phone.Trim(),
            Gender = request.Gender!.Value,
            Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim()
        };

        /// <summary>Applies an update request onto a tracked entity in place.</summary>
        public static void ApplyUpdate(this CustomerEntityModel entity, UpdateCustomerRequest request)
        {
            entity.FirstName = request.FirstName.Trim();
            entity.MiddleName = string.IsNullOrWhiteSpace(request.MiddleName) ? null : request.MiddleName.Trim();
            entity.Email = request.Email.Trim();
            entity.Country = request.Country.Trim();
            entity.Phone = request.Phone.Trim();
            entity.Gender = request.Gender!.Value;
            entity.Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim();
        }
    }
}

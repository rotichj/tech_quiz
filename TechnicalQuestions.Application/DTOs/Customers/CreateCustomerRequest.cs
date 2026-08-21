using System.ComponentModel.DataAnnotations;
using TechnicalQuestions.Domain.Enums;

namespace TechnicalQuestions.Application.DTOs.Customers
{
    /// <summary>Request contract for creating a customer.</summary>
    public class CreateCustomerRequest
    {
        [Required, StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? MiddleName { get; set; }

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Country { get; set; } = string.Empty;

        [Required, Phone, StringLength(30)]
        public string Phone { get; set; } = string.Empty;

        [Required, EnumDataType(typeof(Gender))]
        public Gender? Gender { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }
    }
}

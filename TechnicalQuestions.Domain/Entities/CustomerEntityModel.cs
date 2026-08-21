using TechnicalQuestions.Domain.Enums;

namespace TechnicalQuestions.Domain.Entities
{
    public class CustomerEntityModel : BaseEntityModel
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public required string Email { get; set; }
        public required string Country { get; set; }
        public required string Phone { get; set; }
        public Gender Gender { get; set; }
        public string? Address { get; set; }
    }
}

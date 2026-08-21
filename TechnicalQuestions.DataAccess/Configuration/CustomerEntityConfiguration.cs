using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicalQuestions.Domain.Entities;

namespace TechnicalQuestions.DataAccess.Configuration
{
    public class CustomerEntityConfiguration : IEntityTypeConfiguration<CustomerEntityModel>
    {
        public void Configure(EntityTypeBuilder<CustomerEntityModel> builder)
        {
            builder.ToTable("Customers");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.FirstName).IsRequired().HasMaxLength(100);
            builder.Property(c => c.MiddleName).HasMaxLength(100);
            builder.Property(c => c.Email).IsRequired().HasMaxLength(150);
            builder.Property(c => c.Country).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Phone).IsRequired().HasMaxLength(30);
            builder.Property(c => c.Address).HasMaxLength(250);
            builder.Property(c => c.Gender).HasConversion<string>().HasMaxLength(20);

            builder.Property(c => c.CreatedBy).HasMaxLength(100);
            builder.Property(c => c.UpdatedBy).HasMaxLength(100);
            builder.Property(c => c.DeletedBy).HasMaxLength(100);

            // Uniqueness is enforced only among non-deleted rows so a soft-deleted
            // customer's email can be reused by a new record.
            builder.HasIndex(c => c.Email).IsUnique().HasFilter("[IsDeleted] = 0");

            // Every query against this DbSet transparently excludes soft-deleted customers.
            builder.HasQueryFilter(c => !c.IsDeleted);
        }
    }
}

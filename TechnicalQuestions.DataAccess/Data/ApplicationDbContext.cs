using Microsoft.EntityFrameworkCore;
using TechnicalQuestions.Domain.Entities;

namespace TechnicalQuestions.DataAccess.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> dbContexOptions) : DbContext(dbContexOptions)
    {
        public DbSet<CustomerEntityModel> Customers { get; set; }

        public override int SaveChanges()
        {
            SaveAuditFields();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveAuditFields();
            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

        private void SaveAuditFields()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is BaseEntityModel &&
                           (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                var entity = (BaseEntityModel)entry.Entity;
                if (entry.State == EntityState.Added)
                {
                    entity.CreatedAt = DateTime.UtcNow;
                    entity.CreatedBy ??= "System"; // Replace with actual authenticated user
                }
                else if (entry.State == EntityState.Modified)
                {
                    entity.UpdatedAt = DateTime.UtcNow;
                    entity.UpdatedBy = "System"; // Replace with actual authenticated user
                }
            }
        }
    }
}

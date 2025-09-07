using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WebApp.Models;

namespace WebApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductAudit> ProductAudits => Set<ProductAudit>();

        public override int SaveChanges()
        {
            AddAuditEntries();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            AddAuditEntries();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void AddAuditEntries()
        {
            var now = DateTime.UtcNow;

            var entries = ChangeTracker
                .Entries<Product>()
                .Where(e => e.State != EntityState.Unchanged && e.State != EntityState.Detached)
                .ToList();

            if (entries.Count == 0) return;

            var audits = new List<ProductAudit>(entries.Count);

            foreach (var e in entries)
            {
                var audit = new ProductAudit
                {
                    ProductId = e.Entity.Id,
                    ChangedAtUtc = now,
                    ChangedBy = Thread.CurrentPrincipal?.Identity?.Name ?? "system",
                    Action = e.State.ToString()
                };

                switch (e.State)
                {
                    case EntityState.Added:
                        audit.AfterJson = JsonSerializer.Serialize(e.Entity);
                        break;

                    case EntityState.Modified:
                        audit.BeforeJson = JsonSerializer.Serialize(e.OriginalValues.ToObject());
                        audit.AfterJson = JsonSerializer.Serialize(e.CurrentValues.ToObject());
                        break;

                    case EntityState.Deleted:
                        audit.BeforeJson = JsonSerializer.Serialize(e.OriginalValues.ToObject());
                        break;
                }

                audits.Add(audit);
            }

            ProductAudits.AddRange(audits);
        }
    }
}

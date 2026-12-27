using Microsoft.EntityFrameworkCore;
using Underwriting.Api.Models;

namespace Underwriting.Api.Data;

public class UnderwritingDbContext(DbContextOptions<UnderwritingDbContext> options)
    : DbContext(options)
{
    public DbSet<UnderwritingApplication> Applications => Set<UnderwritingApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UnderwritingApplication>(entity =>
        {
            entity.ToTable("underwriting_applications");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ApplicantName).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Product).HasMaxLength(120).IsRequired();
            entity.Property(x => x.RequestedAmount).HasPrecision(18, 2);
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
        });
    }
}

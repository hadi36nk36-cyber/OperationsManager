using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Persistence.Configurations;

public class CompanyAssetConfiguration : IEntityTypeConfiguration<CompanyAsset>
{
    public void Configure(EntityTypeBuilder<CompanyAsset> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.AssetCode).HasMaxLength(20).IsRequired();
        builder.HasIndex(a => a.AssetCode).IsUnique();
        builder.Property(a => a.Name).HasMaxLength(150).IsRequired();
        builder.Property(a => a.Description).HasMaxLength(500);

        builder.HasOne(a => a.AssignedTo)
            .WithMany()
            .HasForeignKey(a => a.AssignedToId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
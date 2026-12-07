using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Persistence.Configurations;

public class AnnouncementConfiguration : IEntityTypeConfiguration<Announcement>
{
    public void Configure(EntityTypeBuilder<Announcement> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Title).HasMaxLength(150).IsRequired();
        builder.Property(a => a.Content).HasMaxLength(2000).IsRequired();

        builder.HasOne(a => a.PublishedBy)
            .WithMany()
            .HasForeignKey(a => a.PublishedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.TargetDepartment)
            .WithMany()
            .HasForeignKey(a => a.TargetDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
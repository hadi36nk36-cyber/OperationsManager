using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.ValueObjects;

namespace OperationsManager.Api.Persistence.Configurations;

public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    public void Configure(EntityTypeBuilder<LeaveRequest> builder)
    {
        builder.HasKey(l => l.Id);

        builder.Property(l => l.RequestCode).HasMaxLength(20).IsRequired();
        builder.HasIndex(l => l.RequestCode).IsUnique();
        builder.Property(l => l.Reason).HasMaxLength(500);
        builder.Property(l => l.RejectionReason).HasMaxLength(500);

        builder.Property(l => l.StartDate)
    .IsRequired();

        builder.Property(l => l.EndDate)
            .IsRequired();

        builder.HasOne(l => l.Employee)
            .WithMany(e => e.LeaveRequests)
            .HasForeignKey(l => l.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Reviewer)
            .WithMany()
            .HasForeignKey(l => l.ReviewerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
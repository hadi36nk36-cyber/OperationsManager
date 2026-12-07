using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.ValueObjects;

namespace OperationsManager.Api.Persistence.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.PersonnelCode).HasMaxLength(20).IsRequired();
        builder.HasIndex(e => e.PersonnelCode).IsUnique();

        builder.Property(e => e.NationalCode)
            .HasConversion(v => v.Value, v => new NationalCode(v))
            .HasMaxLength(10)
            .IsRequired();
        builder.HasIndex(e => e.NationalCode).IsUnique();

        builder.Property(e => e.FirstName).HasMaxLength(50).IsRequired();
        builder.Property(e => e.LastName).HasMaxLength(50).IsRequired();
        builder.Property(e => e.PhoneNumber).HasMaxLength(15).IsRequired();
        builder.Property(e => e.Email).HasMaxLength(100);
        builder.Property(e => e.Address).HasMaxLength(250);

        builder.Property(e => e.LeaveBalance).HasPrecision(18, 2);

        builder.HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Position)
            .WithMany()
            .HasForeignKey(e => e.PositionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
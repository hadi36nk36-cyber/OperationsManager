using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Persistence.Configurations;

public class MeetingAttendeeConfiguration : IEntityTypeConfiguration<MeetingAttendee>
{
    public void Configure(EntityTypeBuilder<MeetingAttendee> builder)
    {
        builder.HasKey(ma => ma.Id);

        builder.HasIndex(ma => new { ma.MeetingId, ma.EmployeeId }).IsUnique(); // جلوگیری از دعوت تکراری

        builder.HasOne(ma => ma.Meeting)
            .WithMany(m => m.Attendees)
            .HasForeignKey(ma => ma.MeetingId)
            .OnDelete(DeleteBehavior.Cascade); 

        builder.HasOne(ma => ma.Employee)
            .WithMany(e => e.MeetingAttendees)
            .HasForeignKey(ma => ma.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
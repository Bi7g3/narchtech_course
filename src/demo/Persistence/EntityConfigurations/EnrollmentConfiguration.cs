using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.EntityConfigurations;
public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.ToTable("Enrollments");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.ProgressPercentage)
            .HasDefaultValue(0);

        builder.Property(e => e.IsCompleted)
            .HasDefaultValue(false);
        builder.Property(c => c.CreatedDate).IsRequired();
        builder.HasOne(e => e.User)
            .WithMany(e=>e.Enrollments)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Course)
            .WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        // Aynı kullanıcı aynı kursa birden fazla kayıt olamaz
        builder.HasIndex(e => new { e.UserId, e.CourseId }).IsUnique();

        builder.HasQueryFilter(e => !e.DeletedDate.HasValue);

    }

}

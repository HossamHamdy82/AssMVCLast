using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_project.Entities;

namespace MVC_project.Configurations
{
    public class PlanConfigs : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.CreatedAt)
                  .HasDefaultValueSql("GETDATE()");

            builder.ToTable(TB =>
                    TB.HasCheckConstraint("CK_DurationDays", "DurationDays > 0 AND DurationDays <= 365")
            );

            builder.Property(p => p.Price)
                   .HasPrecision(10, 2);

            builder.ToTable(TB =>
                    TB.HasCheckConstraint("CK_Price", "Price > 0")
            );

            builder.Property(p => p.Name)
                   .HasMaxLength(50);

            builder.Property(p => p.Description)
                   .HasMaxLength(200);

        }

       
    }
}

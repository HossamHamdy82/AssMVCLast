using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_project.Entities;

namespace MVC_project.Configurations
{
    public class TrainerConfigs : GymUserConfig<Trainer>
    {
        public override void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);

            builder.HasKey(t => t.Id);

            builder.Property(t => t.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(t => t.HireDate)
                .IsRequired();

            builder.Property(t => t.Specialities)
                .IsRequired();


        }
    }
}

using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_project.Entities;

namespace MVC_project.Configurations
{
    public class SessionConfigs : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
           builder.ToTable(TB =>
                    TB.HasCheckConstraint("CK_Capacity", "Capacity > 0 AND Capacity <= 25")
           );

            builder.ToTable(TB =>
                   TB.HasCheckConstraint("CK_EndTime/StartTime", "EndTime > StartTime")
            );

            builder.HasKey(s => s.Id);

            builder.HasOne(s => s.Trainer)
                   .WithMany(t => t.Sessions)
                   .HasForeignKey(s => s.TrainerId)
                   .OnDelete(DeleteBehavior.Cascade);
        }


    }
}

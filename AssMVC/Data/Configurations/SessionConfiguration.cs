using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Data.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            // Not listed in the spec, but BaseEntity.CreatedAt would otherwise be stored as 0001-01-01
            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Sessions_Capacity", "[Capacity] BETWEEN 1 AND 25");
                t.HasCheckConstraint("CK_Sessions_EndAfterStart", "[EndDate] > [StartDate]");
            });

            // Trainer 1 --- * Session : Cascade (EF convention for a required FK).
            // Written out explicitly so the delete rule is visible.
            builder.HasOne(s => s.Trainer)
                   .WithMany(t => t.Sessions)
                   .HasForeignKey(s => s.TrainerId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Data.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            // Own surrogate key (MemberId + PlanId is not unique), generated from a sequence
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                   .UseHiLo("MembershipSequence");

            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            // Status and IsActive are [NotMapped] computed properties (no columns)

            // Member 1 --- * Membership : Cascade (convention; explicit for clarity)
            builder.HasOne(m => m.Member)
                   .WithMany(m => m.Memberships)
                   .HasForeignKey(m => m.MemberId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Plan 1 --- * Membership : Restrict (a plan with memberships cannot be deleted)
            builder.HasOne(m => m.Plan)
                   .WithMany(p => p.Memberships)
                   .HasForeignKey(m => m.PlanId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

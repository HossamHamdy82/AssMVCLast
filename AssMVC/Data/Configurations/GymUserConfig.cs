using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_project.Entities;

namespace MVC_project.Configurations
{
    public class GymUserConfig<T> : IEntityTypeConfiguration<T>  where T : GymUser
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("varchar");

            builder.Property(u => u.Phone)
                   .IsRequired()
                   .HasMaxLength(11)
                   .HasColumnType("varchar");

            builder.Property(u => u.Email)
                .IsRequired();

            builder.HasIndex(u => u.Email)
                .IsUnique();

            builder.ToTable(TB =>
                    TB.HasCheckConstraint("CK_Email", "Email LIKE '_%@_%._%'")
            );
            builder.ToTable(TB =>
                   TB.HasCheckConstraint("CK_PhoneNumber", "LEN(phoneNumber) = 11 AND " +
                   "(phoneNumber LIKE '010%' OR phoneNumber LIKE '011%' OR phoneNumber LIKE '012%' OR phoneNumber LIKE '015%')")
            );

            builder.ComplexProperty(u => u.Address, address =>
            {
                address.Property(a => a.City)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnType("varchar(50)");

                address.Property(a => a.Street)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnType("varchar(50)");

                address.Property(a => a.BuildingNumber)
                    .IsRequired();
            });

            builder.Property(u => u.DateOfBirth)
                .IsRequired();

            builder.Property(u => u.Gender)
                .IsRequired();
        }

       
    }
}

using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Data.Configurations
{ 
    public abstract class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        protected abstract string TableName { get; }

        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.ToTable(TableName, t =>
            {
                t.HasCheckConstraint($"CK_{TableName}_EmailFormat",
                    "[Email] LIKE '_%@_%._%'");

                t.HasCheckConstraint($"CK_{TableName}_PhoneFormat",
                    "LEN([Phone]) = 11 AND ([Phone] LIKE '010%' OR [Phone] LIKE '011%' OR [Phone] LIKE '012%' OR [Phone] LIKE '015%')");
            });

            builder.Property(x => x.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(x => x.Phone)
                   .HasColumnType("varchar")
                   .HasMaxLength(11);

            
            builder.Property(x => x.Email)
                   .HasMaxLength(100);

            builder.HasIndex(x => x.Email)
                   .IsUnique();

            
            builder.ComplexProperty(x => x.Address);
        }
    }
}

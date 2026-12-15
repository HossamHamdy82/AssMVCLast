using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Data.Configurations
{
    /// <summary>
    /// Shared configuration for every GymUser type (Member and Trainer).
    /// GymUser itself is not mapped to a table: each derived type gets its own table
    /// that contains all the inherited columns.
    /// </summary>
    public abstract class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        // Table name is needed so that check-constraint names are unique per table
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

            // A max length is required here: SQL Server cannot index nvarchar(max)
            builder.Property(x => x.Email)
                   .HasMaxLength(100);

            builder.HasIndex(x => x.Email)
                   .IsUnique();

            // Address is stored in the same table (no separate table)
            builder.ComplexProperty(x => x.Address);
        }
    }
}

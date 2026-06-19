using GymmanagementPL.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymmanagementPL.Data.Configrations
{
    // because GymUser is abstract class we make this configuration generic
    public class GymUserConfigration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(G => G.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(G => G.Email).HasColumnType("varchar").HasMaxLength(100);
            builder.Property(G => G.Phone).HasColumnType("varchar").HasMaxLength(11);

            builder.HasIndex(G => G.Email).IsUnique();
            builder.HasIndex(G => G.Phone).IsUnique();

            builder.OwnsOne(G => G.Address, adressbuilder => 
            {

            adressbuilder.Property(G => G.BuildingNumber).HasColumnName("BuildingNumber");
                adressbuilder.Property(G => G.Street).HasColumnName("Street").HasColumnType("varchar")
                .HasMaxLength(30);
                adressbuilder.Property(G => G.City).HasColumnName("City").HasColumnType("varchar")
                .HasMaxLength(30);
            });
        }
    }
}

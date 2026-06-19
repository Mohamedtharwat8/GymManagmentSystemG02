using GymmanagementPL.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymmanagementPL.Data.Configrations
{
    public class PlanConfigration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(P=>P.Name).HasColumnName("Name").HasColumnType("varchar").HasMaxLength(50);
            builder.Property(P=>P.Description).HasColumnType("varchar").HasMaxLength(200);
            builder.Property(P=>P.Price).HasPrecision(10,2);

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("PlanDurationCheck", "DurationDays Between 1 and 365 ");
            });
        }
    }
}

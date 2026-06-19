using GymmanagementPL.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace GymmanagementPL.Data.Configrations
{
    public class HealthRecordConfigration : IEntityTypeConfiguration<HealthRecord>
    {
        public void Configure(EntityTypeBuilder<HealthRecord> builder)
        {
            builder.ToTable("Members").HasKey(x => x.Id);
            builder.HasOne<Member>().WithOne(X=>X.HealthRecord).HasForeignKey<HealthRecord>(X => X.Id);

            builder.Ignore(x => x.CreatedAt);
            
            builder.Property(x => x.HeightInCm).HasPrecision(5, 2);


            builder.Property(x => x.WeightInKg).HasPrecision(5, 2);
        }
    }
}

using GymmanagementPL.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymmanagementPL.Data.Configrations
{
    public class SessionConfigration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(tb=>
            {
                tb.HasCheckConstraint("SessionCapacityCheck","Capacity Between 1 and 25");
                tb.HasCheckConstraint("SessionDateCheck","EndDate > StartDate");
            });
        }
    }
}

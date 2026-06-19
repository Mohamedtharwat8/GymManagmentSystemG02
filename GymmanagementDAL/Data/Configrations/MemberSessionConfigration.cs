using GymmanagementPL.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymmanagementPL.Data.Configrations
{
    public class MemberSessionConfigration : IEntityTypeConfiguration<MemberSession>
    {
        public void Configure(EntityTypeBuilder<MemberSession> builder)
        {
            builder.HasKey(x => new { x.Session_Id, x.Member_Id });
            builder.Ignore(x => x.Id);

            builder.HasOne(ms => ms.Member)
                   .WithMany()
                   .HasForeignKey(ms => ms.Member_Id)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ms => ms.Session)
                   .WithMany()
                   .HasForeignKey(ms => ms.Session_Id)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.CreatedAt)
                   .HasColumnName("BookingDate")
                   .HasDefaultValueSql("GETDATE()");
        }
    }
}

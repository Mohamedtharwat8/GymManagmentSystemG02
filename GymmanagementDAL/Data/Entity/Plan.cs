using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GymmanagementPL.Data.Entity
{
    public class Plan : BaseEntity
    {
        [Column("Name")]
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        [JsonPropertyName("DurationDays")]
        [Column("DurationDays")]
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        public ICollection<MemberShip> PlanMemberShip{ get; set; }=null!;

    }
}

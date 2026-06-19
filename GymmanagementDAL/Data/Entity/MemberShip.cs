using System.ComponentModel.DataAnnotations.Schema;

namespace GymmanagementPL.Data.Entity
{
    public class MemberShip : BaseEntity
    {
        [Column("EndDate")]
        public DateTime Enddate { get; set; }
        #region Member-MemberShip
        public int MemberId { get; set; }
        public Member Members { get; set; } = null!;

        #endregion

        #region MyRegion
        public int PlanId { get; set; }
        public Plan Plan { get; set; } = null!;

        #endregion       
        [Column("Status")]
        public string? Staues { get; set; }
    }
}

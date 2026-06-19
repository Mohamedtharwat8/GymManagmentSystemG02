namespace GymmanagementPL.Data.Entity
{
    public class Member : GymUser
    {
        // Join Date == CreatedAt from BaseEntity
        public string photo { get; set; } = null!;

        #region HealthRecord-Member
        public HealthRecord HealthRecord { get; set; } = null!;

        #endregion

        #region MemberShip-Member
        public ICollection<MemberShip> memberShips { get; set; } = null!;

        #endregion

        #region Member-MemberSession
        public ICollection<MemberSession> MemberSessions { get; set; } = null!;

        #endregion
    }
}

namespace GymmanagementPL.Data.Entity
{
    public class MemberSession : BaseEntity
    {
        // BookingDate == CreateAt in BaseEntity

        public bool IsAttended { get; set; }

        #region Member-MemberSession
        public int Member_Id { get; set; }
        public Member Member { get; set; } = null!;

        #endregion

        public int Session_Id { get; set; }
        public Session Session { get; set; } = null!;

    }
}

using GymmanagementPL.Data.Entity.Enums;

namespace GymmanagementPL.Data.Entity
{
    public class HealthRecord : BaseEntity
    {
        public decimal HeightInCm { get; set; }
        public decimal WeightInKg { get; set; }
        public BloodType BloodType { get; set; }
        public string? Notes { get; set; }
    }
}

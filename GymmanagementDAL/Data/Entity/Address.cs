using Microsoft.EntityFrameworkCore;

namespace GymmanagementPL.Data.Entity
{
    [Owned]
    public class Address
    {
        public int BuildingNumber { get; set; }
        public string Street { get; set; }= null!;
        public string City { get; set; } = null!;
    }
}

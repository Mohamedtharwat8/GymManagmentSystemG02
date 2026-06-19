using GymmanagementPL.Data.Entity.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymmanagementPL.Data.Entity
{
    public class Trainer : GymUser
    {
        [Column("Specialities")]
        public Specialities Specialities { get; set; }

        public ICollection<Session> TrainerSession { get; set; } = null!;

    }
}

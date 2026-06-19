using GymmanagementDAL.Data.Context;
using GymmanagementDAL.Data.Reposotories.InterFaces;
using GymmanagementPL.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementDAL.Data.Reposotories.Classes
{
    public class MemberShipRepository : GenericRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GymDBContext _dBContext;

        public MemberShipRepository(GymDBContext dBContext) : base(dBContext)
        {
            _dBContext = dBContext;
        }

        public MemberShip? GetByIds(int memberId, int planId)
        {
            return _dBContext.Set<MemberShip>()
                .FirstOrDefault(m => m.MemberId == memberId && m.PlanId == planId);
        }
    }
}

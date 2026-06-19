using GymmanagementPL.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementDAL.Data.Reposotories.InterFaces
{
    public interface IMemberShipRepository :  IGenericRepository<MemberShip>
    {
        MemberShip? GetByIds(int memberId, int planId);
}
}

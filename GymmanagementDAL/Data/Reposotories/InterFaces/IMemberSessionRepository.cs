using GymmanagementPL.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementDAL.Data.Reposotories.InterFaces
{
    public interface IMemberSessionRepository : IGenericRepository<MemberSession>
    {
        IEnumerable<MemberSession> GetSessionsById(int sessionId);
        MemberSession? GetByMemberAndSession(int memberId, int sessionId);

    }
}

using GymmanagementDAL.Data.Context;
using GymmanagementDAL.Data.Reposotories.InterFaces;
using GymmanagementPL.Data.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementDAL.Data.Reposotories.Classes
{
    public class MemberSessionRepository
        : GenericRepository<MemberSession>, IMemberSessionRepository
    {
        private readonly GymDBContext _dBContext;

        public MemberSessionRepository(GymDBContext dBContext)
            : base(dBContext)
        {
            _dBContext = dBContext;
        }

        public MemberSession? GetByMemberAndSession(int memberId, int sessionId)
        {
            return _dBContext.MemberSessions
                .FirstOrDefault(ms => ms.Member_Id == memberId && ms.Session_Id == sessionId);
        }

        public IEnumerable<MemberSession> GetSessionsById(int sessionId)
        {
            return _dBContext.MemberSessions.Where(b=>b.Session_Id == sessionId).Include(b=>b.Member).ToList();
        }
    }
}

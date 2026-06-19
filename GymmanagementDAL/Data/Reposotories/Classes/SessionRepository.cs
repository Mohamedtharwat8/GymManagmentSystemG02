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
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDBContext _dBContext;

        public SessionRepository(GymDBContext dBContext) : base(dBContext)
        {
            _dBContext = dBContext;
        }
        public IEnumerable<Session> GetAllSessionWithTrainerAndCategory()
        {
            return _dBContext.Sessions.Include(x => x.SessionTrainer)
                .Include(x => x.SessionCategory).ToList();
        }

        public int GetCountofBookedSlot(int sessionid)
        {
            return _dBContext.MemberSessions.Where(x => x.Session_Id == sessionid).Count();
        }

        public Session? GetSessionWithTrainerAndCategory(int sessionid)
        {
            return _dBContext.Sessions.Include(x=>x.SessionTrainer)
                .Include(x=>x.SessionCategory).FirstOrDefault(x=>x.Id== sessionid);
        }
    }
}

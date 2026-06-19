using GymmanagementDAL.Data.Reposotories.InterFaces;
using GymmanagementPL.Data.Entity;
using GymmanagmentBLL.Service.Interfaces;
using GymManagmentBLL.ViewModels.AnalyticsViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementBLL.Service.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public AnalyticsViewModel GetAnalutiysData()
        {
            var Sessions = _unitOfWork.GetRepository<Session>().GetAll();
            return new AnalyticsViewModel
            {
                ActiveMembers = _unitOfWork.GetRepository<MemberShip>().GetAll(x=>x.Staues == "Active").Count(),
                TotalMembers = _unitOfWork.GetRepository<Member>().GetAll().Count(),
                TotalTrainer = _unitOfWork.GetRepository<Trainer>().GetAll().Count(),
                UpcomingSessions = Sessions.Where(x=>x.StartDate > DateTime.Now).Count(),
                OngoingSession = Sessions.Where(x=>x.StartDate <= DateTime.Now && x.EndDate >= DateTime.Now).Count(),
                CompleteSession = Sessions.Where(x=>x.EndDate < DateTime.Now).Count()
            };
        }
    }
}

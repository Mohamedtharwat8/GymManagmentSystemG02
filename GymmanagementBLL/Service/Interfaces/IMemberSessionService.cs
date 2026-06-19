using GymmanagementBLL.VieoModels.MemberSessionViewModel;
using GymmanagementBLL.VieoModels.MemberVeiwModel;
using GymmanagementBLL.VieoModels.SessionViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementBLL.Service.Interfaces
{
    public interface IMemberSessionService
    {
        IEnumerable<SessionViewModel> GetAllSessionsWithTrainerAndCategory();
        IEnumerable<MemberSessionViewModel> GetMemberForSession(int id);
        bool CreateBooking(CreateMemberSessionViewModel createBooking);
        IEnumerable<MemberSelectViewModel> GetMembersForDropDown(int id);
        bool DeletaBooking(int memberId, int sessionId);
    }
}

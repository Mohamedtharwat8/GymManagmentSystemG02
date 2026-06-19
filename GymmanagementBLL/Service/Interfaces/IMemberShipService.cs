using GymmanagementBLL.VieoModels.MemberShipViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementBLL.Service.Interfaces
{
    public interface IMemberShipService
    {
        IEnumerable<MemberShipViewModel> GetAllMemberShip();

        CreateMemberShipViewModel GetCreateFromeData();

        bool Create(CreateMemberShipViewModel model);

        bool Cancel(int memberId, int planId);
    }
}

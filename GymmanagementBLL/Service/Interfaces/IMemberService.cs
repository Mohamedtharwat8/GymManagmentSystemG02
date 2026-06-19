using GymmanagementBLL.VieoModels.MemberVeioModel;
using GymmanagementBLL.VieoModels.MemberVeiwModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementBLL.Service.Interfaces
{
    public interface IMemberService
    {
        IEnumerable<MemberViewModel> GetAll();

        bool CreateMember(CreateMemberViewModel createMemberViewModel);

        MemberViewModel? GetMemberDetails(int memberId);

        HealthRecordViewModel? GetMemberHealthRecordDetails(int memberId);

        MemberToUpdateViewModel? GetMemberToUpdate(int memberId);

        bool UpdateMember(int memberId, MemberToUpdateViewModel memberToUpdate);

        bool RemoveMember(int memberId);
    }
}

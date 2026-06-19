using GymmanagementBLL.VieoModels.PlanViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementBLL.Service.Interfaces
{
    public interface IPlanService
    {
        IEnumerable<PlanViewModel> GetAll();
        PlanViewModel? GetPlanById(int planid);
        PlanToUpdateViewModel? GetPlanToUpdate(int planid);
        bool UpdatePlan(int planid, PlanToUpdateViewModel planToUpdate);
        bool Togglestatus(int planid);

    }
}

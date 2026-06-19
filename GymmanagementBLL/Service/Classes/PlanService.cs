using GymmanagementBLL.Service.Interfaces;
using GymmanagementBLL.VieoModels.PlanViewModel;
using GymmanagementDAL.Data.Reposotories.InterFaces;
using GymmanagementPL.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementBLL.Service.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PlanService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IEnumerable<PlanViewModel> GetAll()
        {
            var plans = _unitOfWork.GetRepository<Plan>().GetAll();
            if (plans is null || !plans.Any()) return [];
            return plans.Select(plans => new PlanViewModel
            {
                Id = plans.Id,
                Name = plans.Name,
                Description = plans.Description,
                Price = plans.Price,
                DurationDays = plans.DurationDays,
                IsActive = plans.IsActive
            });
        }

        public PlanViewModel? GetPlanById(int planid)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(planid);
            if (plan is null) return null;
            return new PlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                IsActive = plan.IsActive
            };
        }
        
        public PlanToUpdateViewModel? GetPlanToUpdate(int planid)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(planid);
            if(plan is null || HasActivemembership(planid)) return null;
            return new PlanToUpdateViewModel()
            {
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Name = plan.Name,
            };
        }


        public bool UpdatePlan(int planid, PlanToUpdateViewModel planToUpdate)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(planid);
            if (plan is null || HasActivemembership(planid))  return false;

            (plan.Name, plan.Description, plan.Price, plan.DurationDays) =
                 (planToUpdate.Name, planToUpdate.Description, planToUpdate.Price, planToUpdate.DurationDays);
            _unitOfWork.GetRepository<Plan>().Update(plan);
            return _unitOfWork.SaveChanges()>0;
        }

        public bool Togglestatus(int planid)
        {
            var repo = _unitOfWork.GetRepository<Plan>();
            var plan= repo.GetById(planid);
            if (plan is null || HasActivemembership(planid)) return false;
            plan.IsActive= plan.IsActive == true ? false : true;
            plan.UpdatedAt= DateTime.Now;
            try
            {
                repo.Update(plan);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch 
            {
                return false;
            }
        }

        #region Helper Method
        private bool HasActivemembership(int planid) 
        {
            var activemembership = _unitOfWork.GetRepository<MemberShip>().GetAll(x=>x.PlanId ==  planid && x.Staues == "Active");
            return activemembership.Any();
        }
        #endregion

    }
}

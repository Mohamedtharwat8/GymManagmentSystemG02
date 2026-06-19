using GymmanagementBLL.Service.Interfaces;
using GymmanagementBLL.VieoModels.MemberShipViewModel;
using GymmanagementDAL.Data.Reposotories.InterFaces;
using GymmanagementPL.Data.Entity;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementBLL.Service.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MemberShipService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public IEnumerable<MemberShipViewModel> GetAllMemberShip()
        {
            var memberships = _unitOfWork.GetRepository<MemberShip>().GetAll().ToList();
            var members = _unitOfWork.GetRepository<Member>().GetAll().ToList();
            var plans = _unitOfWork.GetRepository<Plan>().GetAll().ToList();

            return memberships.Select(mp => new MemberShipViewModel()
            {
                MemberName = members.FirstOrDefault(m => m.Id == mp.MemberId)?.Name ?? "Unknown",
                PlanName = plans.FirstOrDefault(p => p.Id == mp.PlanId)?.Name ?? "Unknown",
                StartDate = mp.CreatedAt,
                EndDate = mp.Enddate,
                Staues = mp.Enddate > DateTime.Now ? "Active" : "Expired"
            });
        }




        public CreateMemberShipViewModel GetCreateFromeData()
        {
            var memberRepo = _unitOfWork.GetRepository<Member>();
            var planRepo = _unitOfWork.GetRepository<Plan>();
            return new CreateMemberShipViewModel()
            {
                Members = memberRepo.GetAll().Select(m=> new SelectListItem
                {
                    Value = m.Id.ToString(),

                    Text = m.Name
                }),
                Plans = planRepo.GetAll(p=>p.IsActive).Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Name
                })
            };

        }

        public bool Create(CreateMemberShipViewModel model)
        {
            var membershipRebo = _unitOfWork.GetRepository<MemberShip>();
            var memberRepo = _unitOfWork.GetRepository<Member>();
            var planRepo = _unitOfWork.GetRepository<Plan>();

            var member = memberRepo.GetById(model.MemberId);
            if (member == null)
                return false;

            var plan = planRepo
     .GetAll(p => p.Id == model.PlanId && p.IsActive)
     .FirstOrDefault();

            if (plan == null)
                return false;

            bool hasActiveMembership = membershipRebo
       .GetAll(mp => mp.MemberId == model.MemberId && mp.Enddate > DateTime.Now).Any();
            if (hasActiveMembership)
                return false;

            var memberPlan = new MemberShip
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                CreatedAt = DateTime.Now,
                Enddate = DateTime.Now.AddDays(plan.DurationDays)
            };

            membershipRebo.Add(memberPlan);
            _unitOfWork.SaveChanges();

            return true;
        }


        public bool Cancel(int memberId, int planId)
        {
            var membershipRepo = _unitOfWork.MemberShipRepository;

            var membership = membershipRepo.GetByIds(memberId, planId);
            if (membership == null)
                return false;

            if (membership.Enddate <= DateTime.Now)
                return false;

            membershipRepo.Delete(membership);
            _unitOfWork.SaveChanges();

            return true;
        }
    }
}

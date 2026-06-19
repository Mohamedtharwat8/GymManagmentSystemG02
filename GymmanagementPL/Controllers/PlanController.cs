using GymmanagementBLL.Service.Interfaces;
using GymmanagementBLL.VieoModels.PlanViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymmanagementPL.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public IActionResult Index()
        {
            ViewData["ActivePage"] = "Plans";

            var plans = _planService.GetAll();
            return View(plans);
        }

        public ActionResult Details(int id)
        {
            if (id <= 0)
        { 
                TempData["ErrorMessage"] = "Invalid plan id";
            return RedirectToAction(nameof(Index));
        }
            var plan = _planService.GetPlanById(id);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        public ActionResult Edit(int id) 
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid plan id";
                return RedirectToAction(nameof(Index));
            }
            var plan = _planService.GetPlanToUpdate(id);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan cant be update";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);


        }

        [HttpPost]
        public ActionResult Edit([FromRoute]int id, PlanToUpdateViewModel updateplan)
        {
            if(!ModelState.IsValid)
            {
                ModelState.AddModelError("WrongData", "Check data validation");
                return View(updateplan);
            }
            var result = _planService.UpdatePlan(id, updateplan);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan not updated";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public ActionResult Activate( int id) 
        {
            var result = _planService.Togglestatus(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan status changed successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan status not changed";
            }
            return RedirectToAction(nameof(Index));
        }

    }
}

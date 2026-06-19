using GymmanagementBLL.Service.Classes;
using GymmanagementBLL.Service.Interfaces;
using GymmanagementBLL.VieoModels.MemberShipViewModel;
using Microsoft.AspNetCore.Mvc;

namespace GymmanagementPL.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }

        public IActionResult Index()
        {
            ViewData["ActivePage"] = "Memberships";
            var memberships = _memberShipService.GetAllMemberShip();
            return View(memberships);
        }

        public ActionResult Create()
        {
            var model = _memberShipService.GetCreateFromeData();
            ViewData["Title"] = "Create";

            return View(model);
        }
        [HttpPost]
        public ActionResult Create(CreateMemberShipViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model = _memberShipService.GetCreateFromeData();
                return View(model);
            }

            var result = _memberShipService.Create(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership created successfully!";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = "Failed to create membership. Check if member already has an active plan.";
            model = _memberShipService.GetCreateFromeData();
            return View(model);
        }
        public ActionResult Cancel(int memberid , int planid)
        {

            var result = _memberShipService.Cancel(memberid,planid);
            if (result)
                TempData["SuccessMessage"] = "Membership cancelled successfully!";
            else
                TempData["ErrorMessage"] = "Failed to cancel membership. Maybe it's already expired or doesn't exist.";

            return RedirectToAction(nameof(Index));
        }

    }
}

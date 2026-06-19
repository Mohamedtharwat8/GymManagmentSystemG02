using GymmanagementBLL.Service.Interfaces;
using GymmanagementBLL.VieoModels.MemberSessionViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymmanagementPL.Controllers
{
    public class MemberSessionController : Controller
    {
        private readonly IMemberSessionService _memberSessionService;

        public MemberSessionController(IMemberSessionService memberSessionService)
        {
            _memberSessionService = memberSessionService;
        }

        public ActionResult Index()
        {
            ViewData["ActivePage"] = "Sessions Schedule";
            var sessions = _memberSessionService.GetAllSessionsWithTrainerAndCategory();
            return View(sessions);
        }
        public ActionResult GetMemberForUpcomingSession(int id)
        {
            var members = _memberSessionService.GetMemberForSession(id);
            return View(members);
        }
        public ActionResult GetMemberForOngoingSession(int id)
        {
            var members = _memberSessionService.GetMemberForSession(id);
            return View(members);
        }
        public ActionResult Create(int id)
        {
            LoadDropDownsForMembers(id);
            return View(new CreateMemberSessionViewModel { SessionId = id});
        }
        [HttpPost]
        public ActionResult Create(CreateMemberSessionViewModel createBooking)
        {
            var result = _memberSessionService.CreateBooking(createBooking);
            if (result)
                TempData["SuccessMessage"] = "Booking Created Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Create Booking";

            return RedirectToAction(nameof(GetMemberForOngoingSession), new { id = createBooking.SessionId });
        }
        [HttpPost]
        public IActionResult Cancel(int memberId, int sessionId)
        {
            var result = _memberSessionService.DeletaBooking(memberId, sessionId);

            if (!result)
                return BadRequest("Failed to cancel booking.");

            return RedirectToAction("GetMemberForUpcomingSession");   
        }
        private void LoadDropDownsForMembers(int sessionId)
        {
            var members = _memberSessionService.GetMembersForDropDown(sessionId);
            ViewBag.Memberships = new SelectList(members, "Id", "Name");
        }
    }
}

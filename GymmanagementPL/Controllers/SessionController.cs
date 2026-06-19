using GymmanagementBLL.Service.Interfaces;
using GymmanagementBLL.VieoModels.SessionViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymmanagementPL.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        public IActionResult Index()
        {
            ViewData["ActivePage"] = "Sessions";

            var sessions = _sessionService.GetAllSession();
            return View(sessions);
        }
        public ActionResult Create()
        {
            LoadDropDownCategory();
            LoadDropDownTrainer();

            return View();
        }

        [HttpPost]
        public ActionResult Create(CreateSessionViewModel createSession)
        {
            if (!ModelState.IsValid)
            {
                LoadDropDownCategory();
                LoadDropDownTrainer();
                return View(createSession);
            }
            var result = _sessionService.CreateSession(createSession);
            if (result)
            {
                TempData["SuccessMessage"] = "Session created successfully.";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to create session.";
                LoadDropDownCategory();
                LoadDropDownTrainer();
                return View(createSession);
            }
        }

        public ActionResult Details(int id) 
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Session Id.";
                return RedirectToAction(nameof(Index));
            }
            var session = _sessionService.GetSessionById(id);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }
        public ActionResult Edit(int id) 
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid id";
                return RedirectToAction(nameof(Index));
            }
            var session =_sessionService.GetSessionToUpdate(id);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }
            LoadDropDownTrainer();
            return View(session);
        }

        [HttpPost]
        public ActionResult Edit([FromRoute]int id,UpdateSessionViewModel updateSession) 
        {
            if (!ModelState.IsValid)
            {
                LoadDropDownTrainer();
                return View(updateSession);
            }
            var result = _sessionService.UpdateSession(id, updateSession);
            if (result)
            {
                TempData["SuccessMessage"] = "Session Updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Session Faild to Update.";
            }
            return RedirectToAction(nameof(Index));
        }


        public ActionResult Delete(int id) 
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Session Id.";
                return RedirectToAction(nameof(Index));
            }
            var session = _sessionService.GetSessionById(id);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.SessionId = session.Id;
            return View();

        }
        public ActionResult DeleteConfirmed(int id)
        {
            var result = _sessionService.RemoveSession(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Session Deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Session Cant deleted.";

            }
            return RedirectToAction(nameof(Index));
        }




        private void LoadDropDownCategory()
        {
            var category = _sessionService.GetAllCategoriesForDropDown();
            ViewBag.Categories = new SelectList(category, "Id", "Name");

        }
        private void LoadDropDownTrainer()
        {
            var trainer = _sessionService.GetAllTrainersForDropDown();
            ViewBag.Trainers = new SelectList(trainer, "Id", "Name");

        }
    }
}

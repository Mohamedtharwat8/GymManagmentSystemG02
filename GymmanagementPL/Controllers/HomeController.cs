using GymmanagmentBLL.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymmanagementPL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]

    public class HomeController : Controller
    {
        private readonly IAnalyticsService _analyticsService;

        public HomeController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }
        public ActionResult Index()
        {
            ViewData["ActivePage"] = "Home";

            var data = _analyticsService.GetAnalutiysData();
            return View(data);
        }
    }
}

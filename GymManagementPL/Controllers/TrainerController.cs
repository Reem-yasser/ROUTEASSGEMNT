using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    public class TrainerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public ActionResult GetMember()
        {
            return View();
        }
        public ActionResult CreateMember()
        {
            return View();
        }
    }
}

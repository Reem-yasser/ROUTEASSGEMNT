using GymManagementBLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IAnalyticsService _analyticsService;

        public HomeController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }
        public ActionResult Index()
        {  
            var Data = _analyticsService.GetAnalyyicsData();
            return View(Data);

        }
    }
}






//Methods Called Action in Controllers class
// to call it action not method :
//1 - must be public
//2 - cannot be static method
//3 - cannot be extension method
//4 - cannot be a constructor , getter or setter
//5 - cannot have open generic types
//6 - not a method of the controller base class menf3sh asmi al action asm ze asm methods fe controller
//7 - cannot contain ref or out parameters



//life cycle
// request -> controller(menus of somethings i can so ) -> action (what i can do) -> BLL ->service -> unitofwork->repository->entity



//return View();  // return default [view with action name] view for action
//return View(); // Return default view for action with passing model data
//return View("BBB");  // return specific view for action 
//return View("BBB" , data); // RETURN SPECIFIC VIEW FOR ACTION WITH PASSING MODEL DATA


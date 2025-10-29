using GymManagementBLL.Services.Classes;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {

        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        public ActionResult Index() // Get all plans
        {
            var plans=_planService.GetAllPlans();
            return View(plans);
        }
        public ActionResult Details(int id)
        {
            if(id<=0)
            {
                TempData["ErrorMessage"] = "Invaild Plan Id";
                return RedirectToAction(nameof(Index));
            }
            var plan = _planService.GetPlanById(id);
            if(plan == null)
            {
                TempData["ErrorMessage"] = "Plan Not Fpund";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }


        public ActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invaild Plan Id";
                return RedirectToAction(nameof(Index));
            }
            var plan = _planService.GetPlanToUpdate(id);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan Not Fpund";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpPost]
        public ActionResult Edit( [FromRoute]int id , UpdatePlanViewModel Updatedplan)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invaild Plan Id";
                return View(Updatedplan);
            }
            var model = _planService.UpdatePlan(id , Updatedplan);
            if (model)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan Updated Faild ";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public ActionResult Activate([FromRoute]int id)
        {
          var result = _planService.ToggleStatus(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan Status Unchanged ";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

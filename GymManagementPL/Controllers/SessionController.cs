using GymManagementBLL.Services.Classes;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementBLL.ViewModels.SessionViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;

namespace GymManagementPL.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        public ActionResult Index()
        {
            var sessions = _sessionService.GetAllSession();
            return View(sessions);
        }

        public ActionResult Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invaild Session Id";
                return RedirectToAction(nameof(Index));
            }

            var session = _sessionService.GetSessionById(id);

            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }


        public ActionResult Create()
        {
           LoadDropDownTrainer();
            LoadDropDownCategory();
            return View();
        }
        [HttpPost]
        public ActionResult Create(CreateSessionViewModel CreatedSession)
        {
            if (!ModelState.IsValid)
            {
                LoadDropDownTrainer();
                LoadDropDownCategory();
                ModelState.AddModelError("DataInvalid", "Check Data and Missing Feilds");
                return View(CreatedSession);
            }
            bool IfSessionCreated = _sessionService.CreateSession(CreatedSession);
            if (IfSessionCreated)
            {
                TempData["SuccessMessage"] = "Session Created Successfuly";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Faild To Create Session";
                LoadDropDownTrainer();
                LoadDropDownCategory() ;
                return View(CreatedSession);
            }

        }

        public ActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invaild Session Id";
                return RedirectToAction(nameof(Index));
            }
            var Session = _sessionService.GetSessionToUpdate(id);
            if (Session is null)
            {
                TempData["ErrorMessage"] = " Session Can Not Be Updated";
                return RedirectToAction(nameof(Index));
            }
            LoadDropDownTrainer() ;
            return View(Session);
        }
        [HttpPost]
        public ActionResult Edit([FromRoute] int id, UpdateSessionViewModel updateSession)
        {
            if (!ModelState.IsValid)
            {
                LoadDropDownTrainer();
                return View(updateSession);
            }

            var result = _sessionService.UpdateSession(updateSession, id);
            if (result)
            {
                TempData["SuccessMessage"] = "Session Updated Successfuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Session Updated Faild ";
            }
            return RedirectToAction(nameof(Index));
        }


        

        public ActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invaild Session Id";
                return RedirectToAction(nameof(Index));
            }
            var session = _sessionService.GetSessionById(id);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.SessionId = session.Id;
            return View();
        }

        [HttpPost]
        public ActionResult DeleteConfirmed(int id)
        {
            var result = _sessionService.RemoveSession(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Session Deleted Successfuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Session Faild To Delete ";
            }
            return RedirectToAction(nameof(Index));
        }
        

        #region Helper Method
        private void LoadDropDownTrainer()
        {
            var Trainers = _sessionService.GetTrainerForDropDown();
            ViewBag.Trainers = new SelectList(Trainers, "Id", "Name");
        }
        private void LoadDropDownCategory()
        {
            var Categories = _sessionService.GetCategoryForDropDown();
            ViewBag.Categories = new SelectList(Categories, "Id", "Name");
           
        }
        #endregion
    }
}

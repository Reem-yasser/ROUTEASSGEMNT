using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class MemberController : Controller
    {
        private readonly IMemberServices _memberServices;

        public MemberController(IMemberServices memberServices)
        {
          _memberServices = memberServices;
        }
        #region Get All Members
        public ActionResult Index()
        {
            var member = _memberServices.GetAllMembers();
            return View(member);
        }
        #endregion

        #region Get Member Data

        public ActionResult MemberDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id of Member Can Not Be 0 Or Negative";
                return RedirectToAction(nameof(Index));
            }

            var member = _memberServices.GetMemberDetails(id);

            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        #endregion

        #region Get  HealthRecord
        public ActionResult HealthRecordDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id of Member Can Not Be 0 Or Negative";
                return RedirectToAction(nameof(Index));
            }

            var HealthRecord = _memberServices.GetMemberHealthRecordDetails(id);

            if (HealthRecord is null)
            {
                TempData["ErrorMessage"] = "Health Record Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(HealthRecord);
        }
        #endregion

        #region Create Member

        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateMember(CreateMemberViewModel CreatedMember)
        {
            if(!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data and Missing Feilds");
                return View(nameof(Create) , CreatedMember);
            }
            bool IfMemberCreated=_memberServices.CreateMember(CreatedMember);
            if(IfMemberCreated)
            {
                TempData["SuccessMessage"] = "Member Created Successfuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Faild To Create , Check Phone & Email ";
            }
            return RedirectToAction(nameof(Index));
        }


        #endregion

        #region Edit Member
        public ActionResult MemberEdit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id of Member Can Not Be 0 Or Negative";
                return RedirectToAction(nameof(Index));
            }
            var member=_memberServices.GetMemberToUpdate(id);   
            if (member is null)
            {
                TempData["ErrorMessage"] = " Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]
        public ActionResult MemberEdit([FromRoute]int id ,MemberToUpdateViewModel MemberToEdit)
        {
            if(!ModelState.IsValid)
                return View(MemberToEdit);

            var result=_memberServices.UpdateMemberDetails(id, MemberToEdit);
            if(result)
            {
                TempData["SuccessMessage"] = "Member Updated Successfuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Updated Faild ";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete Member

        public ActionResult Delete (int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id of Member Can Not Be 0 Or Negative";
                return RedirectToAction(nameof(Index));
            }
            var member=_memberServices.GetMemberDetails(id);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MemberId = id;
            return View();
        }

        [HttpPost]
        public ActionResult DeleteConfirmed([FromForm]int id)
        {
            var result=_memberServices.RemoveMember(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Faild To Delete ";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}

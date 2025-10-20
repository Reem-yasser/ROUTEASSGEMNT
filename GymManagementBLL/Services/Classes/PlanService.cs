using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.PlanViewModels;
using GymManagementDAL.Repositories.Interfaces;
using GYMMANGMENTDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    internal class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PlanService(IUnitOfWork unitOfWork)
        {
           _unitOfWork = unitOfWork;
        }
        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var Plans = _unitOfWork.GetRepository<Plan>().GetAll();
            if (Plans == null || !Plans.Any()) return [];

            return Plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                PlanName = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
            });
        }

        public PlanViewModel? GetPlanById(int PlanId)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (plan == null) return null;
            return new PlanViewModel()
            {
                Id = plan.Id,
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                IsActive = plan.IsActive,
            };
        }

        public UpdatePlanViewModel? GetPlanToUpdate(int PlanId)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (plan == null || plan.IsActive == false|| HasActiveMemberships(PlanId)) return null;
            return new UpdatePlanViewModel() 
            { 
                Description = plan.Description,
                DurationDays= plan.DurationDays,
                PlanName= plan.Name,
                Price= plan.Price,
            };

        }

        public bool UpdatePlan(int PlanId, UpdatePlanViewModel UpdatedPlan)
        {
            var Plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (Plan == null || HasActiveMemberships(PlanId)) return false;

           try
            {
                (Plan.Description, Plan.Price, Plan.DurationDays, Plan.UpdatedAt)
               = (UpdatedPlan.Description, UpdatedPlan.Price, UpdatedPlan.DurationDays, DateTime.Now);
                _unitOfWork.GetRepository<Plan>().Update(Plan);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        //soft delete
        public bool ToggleStatus(int PlanId)
        {
            var rep = _unitOfWork.GetRepository<Plan>();
            var plan = rep.GetById(PlanId);
            if (plan is null || HasActiveMemberships(PlanId))  return false; 

            plan.IsActive = plan.IsActive==true ? false :true ;
            plan.UpdatedAt = DateTime.Now;
            ////hea hea 
            //if(plan.IsActive)
            //    plan.IsActive = false ;
            //else
            //    plan.IsActive = true ;
            try
            {
                rep.Update(plan);
                return _unitOfWork.SaveChanges()>0;
            }
            catch
            {
                return false;
            }
        }

     

        #region Helper Method
        private bool HasActiveMemberships (int PlanId)
        {
            var ActiveMemberships = _unitOfWork.GetRepository<Membership>()
                .GetAll(x=>x.PlanId==PlanId && x.Status=="Active"); 
            return ActiveMemberships.Any();

        }
        #endregion
    }
}

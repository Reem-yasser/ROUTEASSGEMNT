using AutoMapper;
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
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PlanService(IUnitOfWork unitOfWork , IMapper mapper)
        {
           _unitOfWork = unitOfWork;
           _mapper = mapper;
        }
        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var Plans = _unitOfWork.GetRepository<Plan>().GetAll();
            if (Plans == null || !Plans.Any()) return [];

            return _mapper.Map<IEnumerable<PlanViewModel>>(Plans);
        }

        public PlanViewModel? GetPlanById(int PlanId)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (plan == null) return null;
            return _mapper.Map<PlanViewModel>(plan);
        }

        public UpdatePlanViewModel? GetPlanToUpdate(int PlanId)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (plan == null || plan.IsActive == false|| HasActiveMemberships(PlanId)) return null;
            return _mapper.Map<UpdatePlanViewModel>(plan);

        }

        public bool UpdatePlan(int PlanId, UpdatePlanViewModel UpdatedPlan)
        {
            var Plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (Plan == null || HasActiveMemberships(PlanId)) return false;

           try
            {
                _mapper.Map(UpdatedPlan, Plan);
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

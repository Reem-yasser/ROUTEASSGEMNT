using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.AnalyticsViewModels;
using GymManagementDAL.Repositories.Classes;
using GymManagementDAL.Repositories.Interfaces;
using GYMMANGMENTDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public AnalyticsViewModel GetAnalyyicsData()
        {
            var session = _unitOfWork.GetRepository<Session>().GetAll();
            return new AnalyticsViewModel
            {
                ActiveMembers = _unitOfWork.GetRepository<Membership>().GetAll(x => x.Status == "Active").Count(),
                TotalMembers = _unitOfWork.GetRepository<Member>().GetAll().Count(),
                TotalTrainers = _unitOfWork.GetRepository<Trainer>().GetAll().Count(),

                // dool kda 3 requests ll database leeh 23ml kda momken 23ml request wa7d ll db w 23mlhom filtrtation hena
                //UpcomingSessions = _unitOfWork.GetRepository<Session>().GetAll(x=>x.StartDate > DateTime.Now).Count(),
                //OngoingSessions = _unitOfWork.GetRepository<Session>().GetAll(x => x.StartDate == DateTime.Now).Count(),
                //CompletedSessions=_unitOfWork.GetRepository<Session>().GetAll(x => x.StartDate < DateTime.Now).Count(),

                UpcomingSessions = session.Count(x => x.StartDate > DateTime.Now),
                OngoingSessions = session.Count(x => x.StartDate == DateTime.Now && x.EndDate >= DateTime.Now),
                CompletedSessions = session.Count(x => x.EndDate < DateTime.Now),
            };
        }
    }
}

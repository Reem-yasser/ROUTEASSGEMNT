using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Repositories.Interfaces;
using GymManagementSystemBLL.ViewModels.SessionViewModels;
using GYMMANGMENTDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork ,IMapper mapper)
        {
           _unitOfWork = unitOfWork;
           _mapper = mapper;
        }

        public bool CreateSession(CreateSessionViewModel CreateSession)
        {
            try
            {
                //Check if the Trianer Exists
                //Check if the Category Exists
                //Check if the StartDate Is Before EndDate
                if (!IsTrianerExists(CreateSession.TrainerId) && !IsCategoryExists(CreateSession.CategoryId) && !IsDateTimeVaild(CreateSession.StartDate, CreateSession.EndDate))
                    return false;
                if (CreateSession.Capacity > 25 || CreateSession.Capacity < 0) return false;

                var SessionEntity = _mapper.Map<Session>(CreateSession);
                _unitOfWork.GetRepository<Session>().Add(SessionEntity);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch(Exception ex) 
            {
                Console.WriteLine($"Creat Session Failed : {ex}");
                return false;
            }
         
        }

        public IEnumerable<SessionViewModel> GetAllSession()
        {
            var Sessions = _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategory();
            if (Sessions.Any()) return [];

            #region Manual Mapping 
            //return Sessions.Select(S => new SessionViewModel
            //{
            //    Id = S.Id,
            //    Description = S.Description,
            //    StartDate = S.StartDate,
            //    EndDate = S.EndDate,
            //    Capacity = S.Capacity,
            //    TrainerName = S.Trainer.Name, //Related data by dafialt not loaded
            //    CategoryName = S.Category.CategoryName, //Related data by dafialt not loaded
            //    AvailableSlots = S.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(S.Id)  // Computed "Capacity - count of bookings for session"

            //}); 
            #endregion

            var MappedSessions = _mapper.Map<IEnumerable<Session> , IEnumerable<SessionViewModel>> (Sessions);
            foreach (var Session in MappedSessions)
                Session.AvailableSlots = Session.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(Session.Id);
            return MappedSessions;
            
            
        }

        public SessionViewModel? GetSessionById(int SessionId)
        {
           var Session = _unitOfWork.SessionRepository.GetSessionWithTrainerAndCategory(SessionId);
            if (Session == null) return null;
            #region ManualMapping
            //return new SessionViewModel
            //{
            //    Description = Session.Description,
            //    TrainerName = Session.Trainer.Name,
            //    CategoryName = Session.Category.CategoryName,
            //    Capacity = Session.Capacity,
            //    StartDate = Session.StartDate,
            //    EndDate = Session.EndDate,
            //    AvailableSlots = Session.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(SessionId),
            //}; 
            #endregion

            var MappedSession = _mapper.Map<Session , SessionViewModel> (Session);
            MappedSession.AvailableSlots = MappedSession.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots (MappedSession.Id);

            return MappedSession;
        }

        public UpdateSessionViewModel? GetSessionToUpdate(int SessionId)
        {
            var Session = _unitOfWork.SessionRepository.GetById(SessionId);
            if (!IsSessionAvailableForUpdating(Session!)) return null;

            return _mapper.Map<UpdateSessionViewModel>(Session);


        }

        public bool UpdateSession(UpdateSessionViewModel UpdateSession, int SessionId)
        {
            try
            {
                var Session = _unitOfWork.SessionRepository.GetById (SessionId);
                if (!IsSessionAvailableForUpdating(Session!)) return false ;
                if (!IsTrianerExists(UpdateSession.TrainerId)) return false ;
                if (!IsDateTimeVaild(UpdateSession.StartDate , UpdateSession.EndDate )) return false ;

                _mapper.Map<UpdateSessionViewModel>(Session);
                Session!.UpdatedAt = DateTime.Now;
                _unitOfWork.SessionRepository.Update(Session);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                {
                    Console.WriteLine($"Update Session Failed :{ex}");
                    return false;
                }
            }
        }



        public bool RemoveSession(int SessionId)
        {
            try
            {
                var Session = _unitOfWork.SessionRepository.GetById(SessionId);
                if(Session is null) return false;
                if(!IsSessionAvailableForRemoving(Session!)) return false ;

                _unitOfWork.SessionRepository.Delete(Session);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Session Deleted Failed:{ex}");
                return false;
            }
        }

        #region Helper methods

        private  bool  IsTrianerExists (int TrainerId)
        {
            return _unitOfWork.GetRepository<Trainer>().GetById (TrainerId) is not null;

        }

        private bool IsCategoryExists(int CategoryId)
        {
            return _unitOfWork.GetRepository<Trainer>().GetById(CategoryId) is not null;

        }
        private bool IsDateTimeVaild(DateTime StartDate , DateTime EndDate)
        {
            return StartDate < EndDate;

        }


        private bool IsSessionAvailableForUpdating (Session session)
        {
            if (session is null) return false;
            // SESSION COMPLETED - NO UPDATED ALLOWED
            if (session.EndDate < DateTime.Now) return false;

            // SESSION STARTED - NO UPDATED ALLOWED
            if (session.StartDate <= DateTime.Now) return false;

            // SESSION HAS ACTIVE BOOKING - NO UPDATED ALLOWED
            var HasActiveBooking = _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id)>0;  
            if (HasActiveBooking) return false;

            return true;
        }
        private bool IsSessionAvailableForRemoving (Session session)
        {
            if (session is null) return false;

            // SESSION STARTED - NO UPDATED ALLOWED
            if (session.StartDate <= DateTime.Now && session.EndDate > DateTime.Now) return false;

            // SESSION IS UPCOMING
            if (session.StartDate > DateTime.Now) return false;

            // SESSION HAS ACTIVE BOOKING - NO UPDATED ALLOWED
            var HasActiveBooking = _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id)>0;  
            if (HasActiveBooking) return false;

            return true;
        }

        #endregion
    }
}


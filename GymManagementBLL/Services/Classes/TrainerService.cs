using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementBLL.ViewModels.TrainerViewModels;
using GymManagementDAL.Repositories.Interfaces;
using GYMMANGMENTDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TrainerService(IUnitOfWork unitOfWork , IMapper mapper)
        {
           _unitOfWork = unitOfWork;
           _mapper = mapper;
        }
        public bool CreateTrainer(CreateTrainerViewModel createdTrainer)
        {
            try
            {
                var Repo = _unitOfWork.GetRepository<Trainer>();
                if (IsEmailExists(createdTrainer.Email) || IsPhoneExists(createdTrainer.Phone)) { return false; }
                var Trainer = _mapper.Map<Trainer>(createdTrainer);
                Repo.Add(Trainer);
                return _unitOfWork.SaveChanges()>0;

            }
            catch 
            {
                return false;
            }
        }

        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
            var Trainers = _unitOfWork.GetRepository<Trainer>().GetAll();
            if (Trainers is null || !Trainers.Any()) return [];

            return _mapper.Map<IEnumerable<TrainerViewModel>>(Trainers);

        }

        public TrainerViewModel? GetTrainerDetails(int TrainerId)
        {
            var Trainer = _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            if (Trainer is null) return null;

            return _mapper.Map<TrainerViewModel>(Trainer);
        }

        public TrainerToUpdateViewModel? GetTrainerToUpdate(int TrainerId)
        {
            var Trainer = _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            if (Trainer is null) return null;

            return _mapper.Map<TrainerToUpdateViewModel>(Trainer);
        }

        public bool RemoveTrainer(int TrainerId)
        {
           var repo = _unitOfWork.GetRepository<Trainer>();
           var TrainerToRemove = repo.GetById(TrainerId);
            if (TrainerToRemove is null || HasActiveSessions(TrainerId)) return false;
            repo.Delete(TrainerToRemove);
            return _unitOfWork.SaveChanges()>0;
        }






        public bool UpdateTrainerDetails(TrainerToUpdateViewModel updatedTrainer, int TrainerId)
        {
            var Repo = _unitOfWork.GetRepository<Trainer>();
            var TrainerToUpdate = Repo.GetById(TrainerId);

            var emailExist = _unitOfWork.GetRepository<Trainer>().GetAll(
             m => m.Email == updatedTrainer.Email && m.Id != TrainerId);

            var PhoneExist = _unitOfWork.GetRepository<Member>().GetAll(
                m => m.Phone == updatedTrainer.Phone && m.Id != TrainerId);

            if (emailExist.Any() || PhoneExist.Any()) return false;


            if (TrainerToUpdate is null) return false;

            _mapper.Map(updatedTrainer, TrainerToUpdate);
            Repo.Update(TrainerToUpdate);
            TrainerToUpdate.UpdatedAt = DateTime.Now;

            return _unitOfWork.SaveChanges() > 0;

        }


        public bool UpdateMemberDetails(int Id, MemberToUpdateViewModel UpdatedMember)
        {
            try
            {
                var emailexist = _unitOfWork.GetRepository<Member>()
                    .GetAll(b => b.Email == UpdatedMember.Email && b.Id != Id);
                var phoneexist = _unitOfWork.GetRepository<Member>()
                    .GetAll(b => b.Phone == UpdatedMember.Phone && b.Id != Id);

                if (emailexist.Any() || phoneexist.Any()) return false;

                var memberRepo = _unitOfWork.GetRepository<Member>(); ;
                var Member = memberRepo.GetById(Id);
                if (Member == null) return false;

                //_mapper.Map<Member>(MemberTOUpdate); // → Creates a NEW Member object from the DTO  , Map<T>()
                _mapper.Map(UpdatedMember, Member); // → Updates the EXISTING Member object with values from the DTO , Map(source, destination)

                memberRepo.Update(Member);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        #region Helper Methods
        private bool IsEmailExists(string email)
        {
            var existing=_unitOfWork.GetRepository<Trainer>()
                .GetAll(t => t.Email == email).Any();
            return existing;
        }

        private bool IsPhoneExists(string Phone)
        {
            var existing = _unitOfWork.GetRepository<Trainer>()
                .GetAll(t => t.Phone == Phone).Any();
            return existing;
        }

        private bool HasActiveSessions(int Id)
        {
            var ActiveSessions = _unitOfWork.GetRepository<Session>()
                .GetAll(s=>s.TrainerId==Id && s.StartDate > DateTime.Now).Any();
            return ActiveSessions;
        }
        #endregion
    }
}

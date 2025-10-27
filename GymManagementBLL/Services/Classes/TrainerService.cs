using AutoMapper;
using GymManagementBLL.Services.Interfaces;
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
            var TrainertoUpdate = Repo.GetById(TrainerId);

            if(TrainertoUpdate is null ||IsEmailExists(updatedTrainer.Email)|| IsPhoneExists(updatedTrainer.Phone))  return false; 

            _mapper.Map(updatedTrainer, TrainertoUpdate);
            TrainertoUpdate.UpdatedAt = DateTime.Now;

            Repo .Update(TrainertoUpdate);
            return _unitOfWork.SaveChanges() > 0;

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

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
    internal class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrainerService(IUnitOfWork unitOfWork)
        {
           _unitOfWork = unitOfWork;
        }
        public bool CreateTrainer(CreateTrainerViewModel createdTrainer)
        {
            try
            {
                var Repo = _unitOfWork.GetRepository<Trainer>();
                if (IsEmailExists(createdTrainer.Email) || IsPhoneExists(createdTrainer.Phone)) { return false; }
                var Trainer = new Trainer()
                { 
                   Name = createdTrainer.Name,
                   Phone = createdTrainer.Phone,
                   Email = createdTrainer.Email,
                   DateOfBirth = createdTrainer.DateOfBirth,
                   Specialties = createdTrainer.Specialties,
                   Gender = createdTrainer.Gender,
                   Address = new Address()
                   {
                       BuildingNumber=createdTrainer.BuildingNumber,
                       City = createdTrainer.City,
                       Street = createdTrainer.Street,
                   }
                };
                Repo.Add(Trainer);
                return _unitOfWork.SaveChanges()>0;

            }
            catch 
            {
                return false;
            }
        }

        public IEnumerable<TrainerViewModel> GetAllTrianers()
        {
            var Trainers = _unitOfWork.GetRepository<Trainer>().GetAll();
            if (Trainers is null || !Trainers.Any()) return [];

            return Trainers.Select(t => new TrainerViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Phone = t.Phone,
                Email = t.Email,
                Specialties =t.Specialties.ToString()
            });

        }

        public TrainerViewModel? GetTrainerDetails(int TrainerId)
        {
            var Trainer = _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            if (Trainer is null) return null;

            return new TrainerViewModel
            {
                Email = Trainer.Email,
                Name = Trainer.Name,
                Phone= Trainer.Phone,
                Specialties=Trainer.Specialties.ToString()
            };
        }

        public TrainerToUpdateViewModel? GetTrainerToUpdate(int TrainerId)
        {
            var Trainer = _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            if (Trainer is null) return null;

            return new TrainerToUpdateViewModel
            {
                Name = Trainer.Name, // for display only
                Phone = Trainer.Phone,
                Email = Trainer.Email,
                BuildingNumber = Trainer.Address.BuildingNumber,
                City = Trainer.Address.City,
                Street = Trainer.Address.Street,
                Specialties = Trainer.Specialties,
            };
        }

        public bool RemoveTrainer(int TrainerId)
        {
           var repo = _unitOfWork.GetRepository<Trainer>();
           var TrainerToRemove = repo.GetById(TrainerId);
            if (TrainerToRemove is null || HasActiveSession(TrainerId)) return false;
            repo.Delete(TrainerToRemove);
            return _unitOfWork.SaveChanges()>0;
        }

        public bool UpdateTrainerDetails(UpdatedTrainerViewModel updatedTrainer, int TrainerId)
        {
            var Repo = _unitOfWork.GetRepository<Trainer>();
            var TrainertoUpdate = Repo.GetById(TrainerId);

            if(TrainertoUpdate is null ||IsEmailExists(updatedTrainer.Email)|| IsPhoneExists(updatedTrainer.Phone))  return false; 

            TrainertoUpdate.Email = updatedTrainer.Email;
            TrainertoUpdate.Phone = updatedTrainer.Phone;
            TrainertoUpdate.Address.BuildingNumber = updatedTrainer.BuildingNumber;
            TrainertoUpdate.Address.City = updatedTrainer.City;
            TrainertoUpdate.Address.Street = updatedTrainer.Street;
            TrainertoUpdate.Specialties = updatedTrainer.Specialties;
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

        private bool HasActiveSession(int Id)
        {
            var ActiveSessions = _unitOfWork.GetRepository<Session>()
                .GetAll(s=>s.TrainerId==Id && s.StartDate > DateTime.Now).Any();
            return ActiveSessions;
        }
        #endregion
    }
}

using GymManagementBLL.ViewModels.TrainerViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Interfaces
{
    public interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAllTrainers();
        bool CreateTrainer(CreateTrainerViewModel createdTrainer);
        TrainerViewModel? GetTrainerDetails(int TrainerId);
        TrainerToUpdateViewModel ? GetTrainerToUpdate (int TrainerId);
        bool UpdateTrainerDetails(TrainerToUpdateViewModel updatedTrainer , int TrainerId);
        bool RemoveTrainer(int TrainerId);
    }
}

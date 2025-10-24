using GymManagementBLL.ViewModels.TrainerViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Interfaces
{
    internal interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAllTrianers();
        bool CreateTrainer(CreateTrainerViewModel createdTrainer);
        TrainerViewModel? GetTrainerDetails(int TrainerId);
        TrainerToUpdateViewModel ? GetTrainerToUpdate (int TrainerId);
        bool UpdateTrainerDetails(UpdatedTrainerViewModel updatedTrainer , int TrainerId);
        bool RemoveTrainer(int TrainerId);
    }
}

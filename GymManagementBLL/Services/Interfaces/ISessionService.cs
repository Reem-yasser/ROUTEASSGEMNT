using GymManagementBLL.ViewModels.SessionViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Interfaces
{
    public interface ISessionService
    {
        IEnumerable<SessionViewModel> GetAllSession();
        SessionViewModel? GetSessionById(int SessionId);
        bool CreateSession(CreateSessionViewModel CreateSession);
        UpdateSessionViewModel? GetSessionToUpdate(int SessionId);
        bool UpdateSession(UpdateSessionViewModel UpdatedSession , int SessionId);
        bool RemoveSession(int SessionId);

        IEnumerable<TrainerSelectViewModel> GetTrainerForDropDown() ;
        IEnumerable<CategorySelectViewModel> GetCategoryForDropDown() ;
    }
}

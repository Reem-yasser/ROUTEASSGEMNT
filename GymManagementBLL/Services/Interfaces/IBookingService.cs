using GymManagementBLL.ViewModels.BookingViewModel;
using GymManagementBLL.ViewModels.MembershipViewModel;
using GymManagementBLL.ViewModels.SessionViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Interfaces
{
    public interface IBookingService
    {
        IEnumerable<SessionViewModel> GetAllSessions();
        IEnumerable<MemberForSessionViewModel> GetMembersForUpcomingBySessionId(int sessionId);
        IEnumerable<MemberForSessionViewModel> GetMembersForOngoingBySessionId(int sessionId);
        IEnumerable<MemberSelectListViewModel> GetMembersForDropDown(int sessionId);
        bool CancelBooking(int MemberId, int SessionId);
        bool CreateNewBooking(CreateBookingViewModel createdBooking);
        bool MemberAttended(int MemberId, int SessionId);
    }
}

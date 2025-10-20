using GymManagementBLL.ViewModels.MemberViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Interfaces
{
    internal interface IMemberServices
    {
        IEnumerable<MemberVeiwModel> GetAllMembers();

        bool CreateMember(CreateMemberViewModel createdMember);
        MemberVeiwModel? GetMemberDetails(int MemberId);
        HealthRecordViewModel? GetMemberHealthRecordDetails (int MemberId);

        MemberToUpdateViewModel? GetMemberToUpdate(int MemberId);

        bool UpdateMemberDetails(int Id, MemberToUpdateViewModel UpdatedMember);

        bool RemoveMember(int MemberId);
    }
}

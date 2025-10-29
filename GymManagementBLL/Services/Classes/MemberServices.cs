using AutoMapper;
using GymManagementBLL.Services.AttachmentService;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementDAL.Repositories.Classes;
using GymManagementDAL.Repositories.Interfaces;
using GYMMANGMENTDAL.Data.Contexts;
using GYMMANGMENTDAL.Entities;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        //ask clr for creating object from services
        // CLR WILL INJECT ADDRESS OF OBJECT IN CONSTRUCTOR
        public MemberServices(IUnitOfWork unitOfWork , IMapper mapper , IAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }

        public IEnumerable<MemberVeiwModel> GetAllMembers()
        {
            var Members = _unitOfWork.GetRepository<Member>().GetAll();

            if (Members is null || !Members.Any()) return [];

            #region Manaual Mapping Way01
            //var MemberViewModels = new List<MemberVeiwModel>();
            //foreach (var Member in Members)
            //{
            //    var memberViewModel = new MemberVeiwModel()
            //    {
            //        Id = Member.Id,
            //        Name = Member.Name,
            //        Email = Member.Email,
            //        Phone= Member.Phone,
            //        Photo= Member.Photo,
            //        Gender=Member.Gender.ToString()

            //    };
            //    MemberViewModels.Add(memberViewModel);
            //} 
            #endregion

            #region Manaual Mapping Way02
            //var MemberViewModels = Members.Select(x => new MemberVeiwModel
            //{
            //    Id = x.Id,
            //    Name = x.Name,
            //    Email = x.Email,
            //    Phone = x.Phone,
            //    Photo = x.Photo,
            //    Gender = x.Gender.ToString()
            //});
            #endregion

            var MemberViewModels = _mapper.Map<IEnumerable<MemberVeiwModel>>(Members);
            return MemberViewModels;

        }

        public bool CreateMember(CreateMemberViewModel createdMember)
        {
            try
            {

                if (IsEmailExists(createdMember.Email) || IsPhoneExists(createdMember.Phone)) return false;

                var PhotoName = _attachmentService.Upload("Members", createdMember.PhotoFile);
                if(string.IsNullOrEmpty(PhotoName)) return false;


                //if not add member and return true if added
                var MemberEntity = _mapper.Map<CreateMemberViewModel , Member>(createdMember);
                MemberEntity.Photo=PhotoName;
                _unitOfWork.GetRepository<Member>().Add(MemberEntity); // ADDED LOCALLY
                var IsCreated = _unitOfWork.SaveChanges()>0;
                if (!IsCreated)
                {
                    _attachmentService.Delete("Members",PhotoName);
                    return false;
                }
                else
                    return IsCreated;
            }
            catch (Exception)
            {
                return false;
            }

        }

        public MemberVeiwModel? GetMemberDetails(int MemberId)
        {
            var Member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
            if (Member == null) return null;

            // mapper.Map<Destination>(source);
            var ViewModel = _mapper.Map<MemberVeiwModel>(Member);
            //Active MmberShip
            var ActiveMemberShip = _unitOfWork.GetRepository<Membership>().GetAll(x => x.MemberId == MemberId && x.Status =="Active").FirstOrDefault();
            if (ActiveMemberShip is not null)
            {
                ViewModel.MembershipStartDate = ActiveMemberShip.CreatedAt .ToShortDateString();
                ViewModel.MembershipEndDate = ActiveMemberShip.EndDate .ToShortDateString();
                var Plan = _unitOfWork.GetRepository<Plan>().GetById(ActiveMemberShip.PlanId);
                ViewModel.PlanName = Plan?.Name;
            }
            return ViewModel;
            
        }

        public HealthRecordViewModel? GetMemberHealthRecordDetails(int MemberId)
        {
            var MemberHealthRecord = _unitOfWork.GetRepository<HealthRecord>().GetById(MemberId);

            if (MemberHealthRecord == null) return null;


            return _mapper.Map<HealthRecordViewModel>(MemberHealthRecord);
        }

        public MemberToUpdateViewModel? GetMemberToUpdate(int MemberId)
        {
           var Member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
            if (Member == null) return null;
            return _mapper.Map<MemberToUpdateViewModel>(Member);
        }

        public bool RemoveMember(int MemberId)
        {
            var MemberRepo = _unitOfWork.GetRepository<Member>();
            var MembershipRepo = _unitOfWork.GetRepository<Membership>();
            var Member = MemberRepo.GetById(MemberId);
            if (Member == null) return false;
            var SessionIds = _unitOfWork.GetRepository<MemberSession>().GetAll(
                x => x.MemberId == MemberId).Select(x => x.SessionId);

            var HasFutureSessions = _unitOfWork.GetRepository<Session>().GetAll(
                X => SessionIds.Contains(X.Id) && X.StartDate > DateTime.Now).Any();

            if (HasFutureSessions) return false;

            var Memberships = MembershipRepo.GetAll(x=>x.MemberId == MemberId);
            try
            {
                if (Memberships.Any())
                {
                    foreach (var membership in Memberships)
                    {
                        MembershipRepo.Delete(membership);
                    }
                }
                MemberRepo.Delete(Member);
                var IsDeleted=_unitOfWork.SaveChanges() >0;
                if(IsDeleted)
                    _attachmentService.Delete(Member.Photo,"Members");
                 return IsDeleted;
            }
            catch 
            {
                 return false;
            }
            
        }

        public bool UpdateMemberDetails(int Id, MemberToUpdateViewModel UpdatedMember)
        {
            try
            {
                var emailexist = _unitOfWork.GetRepository<Member>()
                    .GetAll(b=>b.Email == UpdatedMember.Email && b.Id!=Id);
                var phoneexist = _unitOfWork.GetRepository<Member>()
                    .GetAll(b=>b.Phone == UpdatedMember.Phone && b.Id!=Id);

                if(emailexist.Any() || phoneexist.Any())  return false;

                var memberRepo = _unitOfWork.GetRepository<Member>(); ;
                var Member = memberRepo.GetById(Id);
                if (Member == null) return false;

                //_mapper.Map<Member>(MemberTOUpdate); // → Creates a NEW Member object from the DTO  , Map<T>()
                _mapper.Map(UpdatedMember , Member); // → Updates the EXISTING Member object with values from the DTO , Map(source, destination)

                memberRepo.Update(Member) ;
                return _unitOfWork.SaveChanges()>0;
            }
            catch
            {
                return false;
            }
        }


        #region Helper Methods
        private bool IsEmailExists(string Email)
        {
            return _unitOfWork.GetRepository<Member>().GetAll(x => x.Email == Email).Any();
        }

        private bool IsPhoneExists(string Phone)
        {
            return _unitOfWork.GetRepository<Member>().GetAll(x => x.Phone == Phone).Any();
        }
        #endregion
    }
}


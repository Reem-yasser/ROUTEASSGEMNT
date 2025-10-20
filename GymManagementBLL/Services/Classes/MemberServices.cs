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
    internal class MemberServices : IMemberServices
    {
        private readonly IUnitOfWork _unitOfWork;

        //ask clr for creating object from services
        // CLR WILL INJECT ADDRESS OF OBJECT IN CONSTRUCTOR
        public MemberServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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
            var MemberViewModels = Members.Select(x => new MemberVeiwModel
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
                Photo = x.Photo,
                Gender = x.Gender.ToString()
            });
            #endregion
            return MemberViewModels;

        }

        public bool CreateMember(CreateMemberViewModel createdMember)
        {
            try
            {
                //// check If Phone EXISTS
                //var phoneExists = _memberRopository.GetAll(x => x.Phone == createdMember.Phone).Any();

                //// check If Email EXISTS
                //var EmailExists = _memberRopository.GetAll(x => x.Email == createdMember.Email).Any();

                //// If one of them Existe Return False
                //if (EmailExists || phoneExists) return false;

                if (IsEmailExists(createdMember.Email) || IsPhoneExists(createdMember.Phone)) return false;

                //if not add member and return true if added
                var member = new Member()
                {
                    Name = createdMember.Name,
                    Email = createdMember.Email,
                    Phone = createdMember.Phone,
                    Gender = createdMember.Gender,
                    DateOfBirth = createdMember.DateOfBirth,
                    Address = new Address()
                    {
                        BuildingNumber = createdMember.BuildingNumber,
                        City = createdMember.City,
                        Street = createdMember.Street,
                    },

                    HealthRecord = new HealthRecord()
                    {
                        Height = createdMember.HealthRecordViewModel.Height,
                        Weight = createdMember.HealthRecordViewModel.Weight,
                        BloodType = createdMember.HealthRecordViewModel.BloodType,
                        Note = createdMember.HealthRecordViewModel.Note,
                    }
                };

                _unitOfWork.GetRepository<Member>().Add(member); // ADDED LOCALLY
                return _unitOfWork.SaveChanges()>0;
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

            var ViewModel = new MemberVeiwModel()
            {
                Name = Member.Name,
                Email = Member.Email,
                Phone = Member.Phone,
                Gender = Member.Gender.ToString(),
                DateOfBirth = Member.DateOfBirth.ToShortDateString(),
                Address = $"{Member.Address.BuildingNumber}-{Member.Address.Street}-{Member.Address.City}",
                Photo = Member.Photo,

            };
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


            return new HealthRecordViewModel()
            {
                Height = MemberHealthRecord.Height,
                Weight = MemberHealthRecord.Weight,
                BloodType = MemberHealthRecord.BloodType,
                Note = MemberHealthRecord.Note,
            };
        }

        public MemberToUpdateViewModel? GetMemberToUpdate(int MemberId)
        {
           var Member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
            if (Member == null) return null;
            return new MemberToUpdateViewModel()
            {
                Email = Member.Email,
                Name = Member.Name,
                Phone = Member.Phone,
                Photo = Member.Photo,
                BuildingNumber=Member.Address.BuildingNumber,
                City = Member.Address.City,
                Street = Member.Address.Street,
            };
        }

        public bool RemoveMember(int MemberId)
        {
            var MemberRepo = _unitOfWork.GetRepository<Member>();
            var MembershipRepo = _unitOfWork.GetRepository<Membership>();
            var Member = MemberRepo.GetById(MemberId);
            if (Member == null) return false;
            var HasActiveMemberSession = _unitOfWork.GetRepository<MemberSession>()
                .GetAll(x=> x.MemberId == MemberId && x.Session.StartDate > DateTime.Now).Any();
            if (HasActiveMemberSession) return false;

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
                return _unitOfWork.SaveChanges() >0;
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

                if (IsEmailExists(UpdatedMember.Email) || IsPhoneExists(UpdatedMember.Phone)) return false;
                var Repo = _unitOfWork.GetRepository<Member>(); ;
                var MemberTOUpdate = Repo.GetById(Id);
                if (MemberTOUpdate == null) return false;

                MemberTOUpdate.Email = UpdatedMember.Email;
                MemberTOUpdate.Phone = UpdatedMember.Phone;
                MemberTOUpdate.Address.BuildingNumber = UpdatedMember.BuildingNumber;
                MemberTOUpdate.Address.Street = UpdatedMember.Street;
                MemberTOUpdate.Address.City = UpdatedMember.City;

                MemberTOUpdate.UpdatedAt= DateTime.Now;
                Repo.Update(MemberTOUpdate) ;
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


using GymmanagementBLL.Service.Interfaces;
using GymmanagementBLL.Service.Interfaces.IAttachmentService;
using GymmanagementBLL.VieoModels.MemberVeioModel;
using GymmanagementBLL.VieoModels.MemberVeiwModel;
using GymmanagementDAL.Data.Reposotories.InterFaces;
using GymmanagementPL.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementBLL.Service.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IUnitOfWork unitOfWork , IAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork;
            _attachmentService = attachmentService;
        }

   #region Object
        //private readonly IGenericRepository<Member> _memberRepository;
        //private readonly IGenericRepository<MemberShip> _membershipRepository;
        //private readonly IPlanRposotory _planRposotory;
        //private readonly IGenericRepository<HealthRecord> _healthRecordRepository;
        //private readonly IGenericRepository<MemberSession> _membersessionRepository;

        //public MemberService(IGenericRepository<Member> memberRepository ,
        //    IGenericRepository<MemberShip> membershipRepository,
        //    IPlanRposotory planRposotory,
        //    IGenericRepository<HealthRecord> healthRecordRepository
        //    ,IGenericRepository<MemberSession> membersessionRepository)
        //{
        //    _memberRepository = memberRepository;
        //    _membershipRepository = membershipRepository;
        //    _planRposotory = planRposotory;
        //    _healthRecordRepository = healthRecordRepository;
        //    _membersessionRepository = membersessionRepository;
        //}

        #endregion
        public bool CreateMember(CreateMemberViewModel createMemberViewModel)
        {
            try
            {
                if (IsEmailExist(createMemberViewModel.Email) || IsPhoneExist(createMemberViewModel.Phone))
                    return false;
                var photoName = _attachmentService.Upload("members", createMemberViewModel.PhotoFile);
                
                var member = new Member()
                {
                    Name = createMemberViewModel.Name,
                    Email = createMemberViewModel.Email,
                    Phone = createMemberViewModel.Phone,
                    Gender = createMemberViewModel.Gender,
                    DateOfBirth = createMemberViewModel.DateOfBirth,
                    Address = new Address()
                    {
                        BuildingNumber = createMemberViewModel.BuildingNumber,
                        Street = createMemberViewModel.Street,
                        City = createMemberViewModel.City
                    },
                    HealthRecord = new HealthRecord()
                    {
                        HeightInCm = createMemberViewModel.HealthRecord.Height,
                        WeightInKg = createMemberViewModel.HealthRecord.Weight,
                        BloodType = createMemberViewModel.HealthRecord.BloodType,
                        Notes = createMemberViewModel.HealthRecord.Note
                    }
                   

                };

                if (string.IsNullOrEmpty(photoName)) return false;
                    member.photo = photoName;
                _unitOfWork.GetRepository<Member>().Add(member);
                var Iscreated = _unitOfWork.SaveChanges()>0;
                if (!Iscreated)
                {
                    _attachmentService.Delete(photoName, "members");
                    return false;
                }
                else
                {
                    return Iscreated;
                }
            
                }
            catch (Exception)
            {

                return false;
            }
        }
            

        public IEnumerable<MemberViewModel> GetAll()
        {
            var members = _unitOfWork.GetRepository<Member>().GetAll();
            if (members is null || !members.Any()) return [];
            #region Way01
            //var Memberviewmodel = new List<MemberViewModel>();
            //foreach (var member in members )
            //{
            //    var memberviewmodel = new MemberViewModel
            //    {
            //        Id = member.Id,
            //        Photo = member.photo,
            //        Name = member.Name,
            //        Email = member.Email,
            //        Phone = member.Phone,
            //        Gender = member.Gender.ToString()
            //    };
            //    Memberviewmodel.Add(memberviewmodel);
            //} 
            #endregion
            var Memberviewmodel = members.Select(member => new MemberViewModel
            {
                Id = member.Id,
                Photo = member.photo,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString()
            });
            return Memberviewmodel;
        }

        public MemberViewModel? GetMemberDetails(int memberId)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(memberId);
            if (member is null) return null;
            var veiwmodel = new MemberViewModel()
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.Address.BuildingNumber}, {member.Address.Street}, {member.Address.City}",
                Photo = member.photo,
            };
            //active Membership
            var ActiveMemberShip = _unitOfWork.GetRepository<MemberShip>().GetAll(x => x.MemberId == memberId && x.Staues == "Active")
                .FirstOrDefault();
            if (ActiveMemberShip is not null) 
            {
                veiwmodel.MembershipStartDate = ActiveMemberShip.CreatedAt.ToShortDateString();
                veiwmodel.MembershipEndDate = ActiveMemberShip.Enddate.ToShortDateString();
                var plan = _unitOfWork.GetRepository<Plan>().GetById(ActiveMemberShip.PlanId);
                veiwmodel.Name = plan?.Name ?? veiwmodel.Name;
            }
            return veiwmodel;
        }

        public HealthRecordViewModel? GetMemberHealthRecordDetails(int memberId)
        {
            var healthRecord = _unitOfWork.GetRepository<HealthRecord>().GetById(memberId);
            if (healthRecord is null) return null;
            return new HealthRecordViewModel()
            {
                Height = healthRecord.HeightInCm,
                Weight = healthRecord.WeightInKg,
                BloodType = healthRecord.BloodType,
                Note = healthRecord.Notes
            };
        }

        public MemberToUpdateViewModel? GetMemberToUpdate(int memberId)
        {
            var Member = _unitOfWork.GetRepository<Member>().GetById(memberId);
            if (Member is null) return null;
            return new MemberToUpdateViewModel()
            {
                Email = Member.Email,
                Name = Member.Name,
                Phone = Member.Phone,
                Photo = Member.photo,
                BuildingNumber = Member.Address.BuildingNumber,
                Street = Member.Address.Street,
                City = Member.Address.City
            };
        }

        public bool UpdateMember(int memberId, MemberToUpdateViewModel memberToUpdate)
        {
            try
            {
                //var EmailExist = _memberRepository.GetAll(x => x.Email == memberToUpdate.Email).Any();
                //var PhoneExist = _memberRepository.GetAll(x=>x.Phone == memberToUpdate.Phone).Any();
                //if (EmailExist || PhoneExist) return false;
                var phonexist = _unitOfWork.GetRepository<Member>().GetAll(x => x.Phone == memberToUpdate.Phone && x.Id != memberId);
                var emailexist = _unitOfWork.GetRepository<Member>().GetAll(x => x.Email == memberToUpdate.Email && x.Id != memberId);
                if(emailexist.Any() || phonexist.Any())
                    return false;

                var memberRepo = _unitOfWork.GetRepository<Member>();
                var member = memberRepo.GetById(memberId);
                if (member is null) return false;
                member.Name = memberToUpdate.Name;
                member.Phone = memberToUpdate.Phone;
                member.Email = memberToUpdate.Email;
                member.photo = memberToUpdate.Photo; 
                member.Address.BuildingNumber = memberToUpdate.BuildingNumber;
                member.Address.Street = memberToUpdate.Street;
                member.Address.City = memberToUpdate.City;
                
                memberRepo.Update(member);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public bool RemoveMember(int memberId)
        {
            var memberRepo = _unitOfWork.GetRepository<Member>();
            var member = memberRepo.GetById(memberId);
            if (member is null) return false;
            var HasActiveMemberSession = _unitOfWork.GetRepository<MemberSession>()
                .GetAll(x=>x.Member_Id == memberId && x.Session.StartDate > DateTime.Now ).Any();
            if (HasActiveMemberSession) return false;
            var memberRepoShip = _unitOfWork.GetRepository<MemberShip>();
            var memberShips = memberRepoShip.GetAll(x => x.MemberId == memberId);
            try 
            {
                if (memberShips.Any())
                {


                    foreach (var membership in memberShips)
                    {
                        memberRepoShip.Delete(membership);
                    }


                }
                memberRepo.Delete(member);
                var IsDeleted = _unitOfWork.SaveChanges() > 0;
                if (IsDeleted)
                    _attachmentService.Delete(member.photo, "members");
                return IsDeleted;

            }

            catch
            {
                return false;
            }
        }



        #region Helper Method
        private bool IsEmailExist(string email)
        {
            return _unitOfWork.GetRepository<Member>().GetAll(x => x.Email == email).Any();
        }
        private bool IsPhoneExist(string phone)
        {
            return _unitOfWork.GetRepository<Member>().GetAll(x => x.Phone == phone).Any();
        }
        #endregion
    }

}

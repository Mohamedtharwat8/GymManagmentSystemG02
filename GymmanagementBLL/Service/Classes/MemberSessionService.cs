using AutoMapper;
using GymmanagementBLL.Service.Interfaces;
using GymmanagementBLL.VieoModels.MemberSessionViewModel;
using GymmanagementBLL.VieoModels.MemberVeiwModel;
using GymmanagementBLL.VieoModels.SessionViewModel;
using GymmanagementDAL.Data.Reposotories.InterFaces;
using GymmanagementPL.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementBLL.Service.Classes
{
    public class MemberSessionService : IMemberSessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MemberSessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public bool CreateBooking(CreateMemberSessionViewModel createBooking)
        {
            if (createBooking == null)
                throw new Exception("createBooking is null!");

            var session = _unitOfWork.sessionRepository.GetById(createBooking.SessionId);
            if (session == null || session.StartDate <= DateTime.Now)
                return false;
            if (_unitOfWork.memberSessionRepository == null) throw new Exception("MembershipRepository is null!");

            var activeMembership = _unitOfWork.GetRepository<MemberShip>()
    .Get(m =>
        m.MemberId == createBooking.MemberId &&
        m.Enddate > DateTime.Now);

            if (activeMembership == null)
                return false;


            var availableSlots = session.Capacity - _unitOfWork.sessionRepository.GetCountofBookedSlot(session.Id);
            if (availableSlots == 0) return false;

            var booking = _mapper.Map<MemberSession>(createBooking);
            booking.IsAttended = false;
            _unitOfWork.memberSessionRepository.Add(booking);
            return _unitOfWork.SaveChanges() > 0;


        }

        public IEnumerable<SessionViewModel> GetAllSessionsWithTrainerAndCategory()
        {
            var sessions = _unitOfWork.sessionRepository.GetAllSessionWithTrainerAndCategory();
            if (sessions == null) return [];

            var sessionVms = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
            foreach (var session in sessionVms)
                session.AvailableSolt = session.Capacity - _unitOfWork.sessionRepository.GetCountofBookedSlot(session.Id);
            return sessionVms;
        }

        public IEnumerable<MemberSessionViewModel> GetMemberForSession(int id)
        {
            var bookingRepo = _unitOfWork.memberSessionRepository;
            var membersForSession = bookingRepo.GetSessionsById(id);

            var memberForSession = _mapper.Map<IEnumerable<MemberSessionViewModel>>(membersForSession);
            return memberForSession;
        }
        public bool DeletaBooking(int memberId, int sessionId)
        {
            var booking = _unitOfWork.memberSessionRepository.GetByMemberAndSession(memberId, sessionId);

            if (booking == null) return false;

            _unitOfWork.memberSessionRepository.Delete(booking);
            return _unitOfWork.SaveChanges() > 0;
        }
        public IEnumerable<MemberSelectViewModel> GetMembersForDropDown(int id)
        {
            var bookingRepo = _unitOfWork.memberSessionRepository;
            var bookedMemberIds = bookingRepo
                .GetAll(s => s.Session_Id == id)
                .Select(b => b.Member_Id)
                .ToList();
            var membersAvailable = _unitOfWork.GetRepository<Member>()
                .GetAll(m => !bookedMemberIds.Contains(m.Id));
            var memberSelectVms = _mapper.Map<IEnumerable<MemberSelectViewModel>>(membersAvailable);
            return memberSelectVms;
        }
    }
}

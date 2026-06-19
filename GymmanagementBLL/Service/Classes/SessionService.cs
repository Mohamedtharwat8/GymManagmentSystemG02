using AutoMapper;
using GymmanagementBLL.Service.Interfaces;
using GymmanagementBLL.VieoModels.SessionViewModel;
using GymmanagementDAL.Data.Reposotories.InterFaces;
using GymmanagementPL.Data.Entity;
using Microsoft.EntityFrameworkCore.ValueGeneration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementBLL.Service.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public IEnumerable<TrainerSelectViewModel> GetAllTrainersForDropDown()
        {
            var trainers = _unitOfWork.GetRepository<Trainer>().GetAll();
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }

        public IEnumerable<CategorySelectViewModel> GetAllCategoriesForDropDown()
        {
            var category = _unitOfWork.GetRepository<Category>().GetAll();
            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(category);
        }

        public bool CreateSession(CreateSessionViewModel createSession)
        {
            try 
            {
                //Check if Trainer is Exist
                if (!IsTrainerExist(createSession.TrainerId)) return false;
                //Check if Category is Exist
                if (!IsCategoryExist(createSession.CategoryId)) return false;
                //Check if StartDate is before EndDate
                if (!IsDateTimeValid(createSession.StartDate, createSession.EndDate)) return false;
                if (createSession.Capacity > 25 || createSession.Capacity < 0) return false;
                var sessionEntity = _mapper.Map<Session>(createSession);
                _unitOfWork.GetRepository<Session>().Add(sessionEntity);
                return _unitOfWork.SaveChanges() > 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Create Session Faild {ex}");
                return false;
            }
        }

        public UpdateSessionViewModel? GetSessionToUpdate(int sessionid)
        {
            var Session = _unitOfWork.sessionRepository.GetById(sessionid);
            if(!IsSessionAvailableToUpdate(Session!)) return null;
            return _mapper.Map<UpdateSessionViewModel>(Session);
        }
        public bool UpdateSession(int sessionid, UpdateSessionViewModel updateSession)
        {
            try 
            {
                var Session= _unitOfWork.sessionRepository.GetById(sessionid);
                if(!IsSessionAvailableToUpdate(Session!)) return false;
                if(!IsTrainerExist(updateSession.TrainerId)) return false;
                if(!IsDateTimeValid(updateSession.StartDate,updateSession.EndDate)) return false;
                Session= _mapper.Map(updateSession,Session);
                Session!.UpdatedAt= DateTime.Now;
                _unitOfWork.GetRepository<Session>().Update(Session);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Update Session Faild {ex}");
                return false;
            }
        }
      
        public bool RemoveSession(int sessionid)
        {
            try 
            {
                var session = _unitOfWork.sessionRepository.GetById(sessionid);
                if(!IsSessionAVailbleForRemoving(session!)) return false;
                _unitOfWork.GetRepository<Session>().Delete(session!);
                return _unitOfWork.SaveChanges() > 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Remove Session Faild {ex}");
                return false;
            }
        }


        public IEnumerable<SessionViewModel> GetAllSession()
        {
            var session = _unitOfWork.sessionRepository.GetAllSessionWithTrainerAndCategory();
            if (!session.Any()) return [];
            //return sessions.Select(s => new SessionViewModel
            //{
            //    Id = s.Id,
            //    Description = s.Description,
            //    StartDate = s.StartDate,
            //    EndDate = s.EndDate,
            //    Capacity = s.Capacity,
            //    TrainerName = s.SessionTrainer.Name,
            //    CategoryName = s.SessionCategory.CategoryName.ToString(),
            //    //AvailbleSlot = capcty - count of booking per session
            //    AvailableSolt = s.Capacity - _unitOfWork.sessionRepository.GetCountofBookedSlot(s.Id)
            //});
            var mappedSession = _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(session);
            foreach (var sessions in mappedSession)
            {
                sessions.AvailableSolt=sessions.Capacity - _unitOfWork.sessionRepository.GetCountofBookedSlot(sessions.Id);
            }
           return mappedSession;
        }

        public SessionViewModel? GetSessionById(int sessionid)
        {
            var session = _unitOfWork.sessionRepository.GetSessionWithTrainerAndCategory(sessionid);
            if(session is null) return null;

            var mappedsession = _mapper.Map<Session,SessionViewModel>(session);
            mappedsession.AvailableSolt = mappedsession.Capacity - _unitOfWork.sessionRepository.GetCountofBookedSlot(mappedsession.Id);
            return mappedsession;
        }



        #region Healper Method
        private bool IsTrainerExist(int trained)
        {
            return _unitOfWork.GetRepository<Trainer>().GetById(trained) is not null;
        }
        private bool IsCategoryExist(int categoryId)
        {
            return _unitOfWork.GetRepository<Category>().GetById(categoryId) is not null;
        }
        private bool IsDateTimeValid(DateTime startDate,DateTime endDate)
        {
            return startDate < endDate;
        }

        private bool IsSessionAvailableToUpdate(Session session)
        {
            if (session is null) return false;
            //if session completed
            if (session.EndDate < DateTime.Now) return false;
            //if session Started
            if (session.StartDate <= DateTime.Now) return false;
            //if session have activ booking
            var HasActiveBooking = _unitOfWork.sessionRepository.GetCountofBookedSlot(session.Id) > 0;
            if (HasActiveBooking) return false;
            return true;
        }

        private bool IsSessionAVailbleForRemoving(Session session)
        {
            if (session is null) return false;
            //if session started
            if (session.StartDate <= DateTime.Now && session.EndDate > DateTime.Now) return false;
            //if session is Upcoming
            if(session.StartDate > DateTime.Now) return false;
            //if session have activ booking
            var HasActiveBooking = _unitOfWork.sessionRepository.GetCountofBookedSlot(session.Id) > 0;
            if (HasActiveBooking) return false;
            return true;
        }



        #endregion
    }
}

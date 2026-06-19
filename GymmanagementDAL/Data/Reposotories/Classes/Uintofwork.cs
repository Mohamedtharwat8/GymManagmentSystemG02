using GymmanagementDAL.Data.Context;
using GymmanagementDAL.Data.Reposotories.InterFaces;
using GymmanagementPL.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementDAL.Data.Reposotories.Classes
{
    public  class Uintofwork : IUnitOfWork
    {
        private readonly Dictionary<Type, object> _repositories = new();

        private readonly GymDBContext _dBContext;
        private readonly IMemberShipRepository memberShipRepository;

        public Uintofwork(GymDBContext dBContext, ISessionRepository sessionRepository
            , IMemberSessionRepository memberSessionRepository
            ,IMemberShipRepository memberShipRepository)
        {
            _dBContext = dBContext;
            this.sessionRepository = sessionRepository;
            this.memberSessionRepository = memberSessionRepository;
            this.memberShipRepository = memberShipRepository;
        }

        public IMemberShipRepository MemberShipRepository => new MemberShipRepository(_dBContext);


        public ISessionRepository sessionRepository { get; }

        public IMemberSessionRepository memberSessionRepository { get; }

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            //TEntity == Member
            var EntityType = typeof(TEntity);
            if(_repositories.TryGetValue(EntityType, out var repo))
                return (IGenericRepository<TEntity>)repo;
            var Newrepo = new GenericRepository<TEntity>(_dBContext);
            _repositories[EntityType] = Newrepo;
            return Newrepo;

        }

        public int SaveChanges()
        {
            return _dBContext.SaveChanges();
        }
    }
}

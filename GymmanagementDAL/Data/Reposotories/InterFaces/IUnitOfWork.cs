using GymmanagementPL.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementDAL.Data.Reposotories.InterFaces
{
    public interface IUnitOfWork
    {
        IMemberShipRepository MemberShipRepository { get; }
        public IMemberSessionRepository memberSessionRepository { get; }
        public ISessionRepository sessionRepository { get; }
        IGenericRepository<TEntity>GetRepository<TEntity>() where TEntity  : BaseEntity, new();



        int SaveChanges();
        //iam o
    }
}

using GymmanagementPL.Data.Entity;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementDAL.Data.Reposotories.InterFaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        TEntity? Get(Expression<Func<TEntity, bool>> predicate);
        IEnumerable<TEntity> GetAll(Func<TEntity,bool>? condition=null);
        TEntity? GetById(int id);
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
    }
}

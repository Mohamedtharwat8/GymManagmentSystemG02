using GymmanagementDAL.Data.Context;
using GymmanagementDAL.Data.Reposotories.InterFaces;
using GymmanagementPL.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementDAL.Data.Reposotories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly GymDBContext _dBContext;

        public GenericRepository(GymDBContext dBContext)
        {
            _dBContext = dBContext;
        }
        public void Add(TEntity entity) => _dBContext.Set<TEntity>().Add(entity);


        public void Delete(TEntity entity) => _dBContext.Set<TEntity>().Remove(entity);


        public IEnumerable<TEntity> GetAll(Func<TEntity, bool>? condition = null)
        {
            if (condition is null)
            {
                return _dBContext.Set<TEntity>().ToList();
            }
            else
            {
                return _dBContext.Set<TEntity>().Where(condition).ToList();
            }
        }

        public TEntity? GetById(int id) => _dBContext.Set<TEntity>().Find(id);
        
        public void Update(TEntity entity) => _dBContext.Set<TEntity>().Update(entity);

        public TEntity? Get(Expression<Func<TEntity, bool>> predicate)
        {
            return _dBContext.Set<TEntity>().FirstOrDefault(predicate);
        }


    }
}

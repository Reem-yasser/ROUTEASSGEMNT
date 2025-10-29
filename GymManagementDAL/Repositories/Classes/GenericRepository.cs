using GymManagementDAL.Data.Migrations;
using GymManagementDAL.Repositories.Interfaces;
using GYMMANGMENTDAL.Data.Contexts;
using GYMMANGMENTDAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Classes
{
    // momken 23ml repo tani 8er al generic bs fe 7ala wa7da bs lw hekon fe 7aga zeada e3ni be3ml 7aga 8er
    // add,delete,update,getall,getbyid
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly GymDbContext _dbContext;
        public GenericRepository(GymDbContext dbcontext)
        {
            _dbContext = dbcontext;
        }
        public void Add(TEntity entity) => _dbContext.Set<TEntity>().Add(entity);

        public void Delete(TEntity entity) => _dbContext.Set<TEntity>().Remove(entity);


        public IEnumerable<TEntity> GetAll(Func<TEntity, bool>? Condition = null)
        {
            if (Condition == null) 
                return _dbContext.Set<TEntity>().AsNoTracking().ToList();
            else
                return _dbContext.Set<TEntity>().AsNoTracking().Where(Condition) .ToList();
        }

        public TEntity? GetById(int Id) => _dbContext.Set<TEntity>().Find(Id);
        

        public void Update(TEntity entity) => _dbContext.Set<TEntity>().Update(entity);

        public bool Exists(Func<TEntity, bool> predicate) => _dbContext.Set<TEntity>().Any(predicate);
        



    }
}

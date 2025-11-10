using DomainLayer.Contracts;
using DomainLayer.Models;
using PresistenceLayer.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresistenceLayer.Repositories
{
    public class UnitOfWork(StoreDbContext _dbContext) : IUnitOfWork
    {
        
        private readonly Dictionary<string, object> _repositories = [];
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var typeName= typeof(TEntity).Name;
            //if(_repositories.ContainsKey(typeName) )
            //    return (IGenericRepository<TEntity, TKey>)_repositories[typeName];

            if(_repositories.TryGetValue(typeName , out object? value))
                return (IGenericRepository<TEntity, TKey>)value;
            else
            {
                // creating object
                var rapo = new GenericRepository<TEntity,TKey>(_dbContext);

                //_repositories[typeName] = rapo; // store repo in dictionary
                _repositories.Add(typeName, rapo);
                return rapo;
            }

        }

        public async Task<int> SaveChangesAsync() => await _dbContext.SaveChangesAsync();
      
    }
}

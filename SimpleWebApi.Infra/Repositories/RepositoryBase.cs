using Microsoft.EntityFrameworkCore;
using SimpleWebApi.Infra.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleWebApi.Infra.Repositories
{
    public abstract class RepositoryBase<T> : IRepository<T> where T : class
    {
        private readonly DbContext _dbContext;
        protected DbContext Context => _dbContext;

        protected RepositoryBase(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task DeleteAsync(int id)
        {
            var itemToDelete = await _dbContext.FindAsync<T>(id);
            _dbContext.Remove<T>(itemToDelete);
        }

        public abstract IQueryable<T> GetAll();

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbContext.FindAsync<T>(id);
        }

        public async Task InsertAsync(T item)
        {
            await _dbContext.AddAsync<T>(item);
        }

        public async Task SaveAsync()
        {
            await _dbContext.SaveChangesAsync();
        }

        public abstract IEnumerable<T> Find(Predicate<T> predicate);
    }
}

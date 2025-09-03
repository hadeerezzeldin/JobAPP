using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Interfaces;
using JopApp.Infrastructure.DBContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace JopApp.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly JobAppContext context;

        public GenericRepository(JobAppContext context)
        {
            this.context = context;
        }
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await context.Set<T>().ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await context.Set<T>().FindAsync(id);
        }

        public async Task AddAsync(T entity)
        {
            await context.AddAsync(entity);
           
        }

        public async Task UpdateAsync(T entity)
        {
           //return await context.Set<T>().Update(entity);
           context.Entry(entity).State =  EntityState.Modified;
            

        }

        public async Task DeleteAsync(int id)
        {
           T entity = await GetByIdAsync(id);
            context.Set<T>().Remove(entity);
     
        }
        public async Task SaveChangesAsync()
        {
            context.SaveChangesAsync();
        }

    }
}

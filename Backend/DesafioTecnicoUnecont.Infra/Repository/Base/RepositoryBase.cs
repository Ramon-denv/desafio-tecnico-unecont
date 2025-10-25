using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DesafioTecnicoUnecont.Domain.Entity.Base;
using DesafioTecnicoUnecont.Domain.Interface.Repository.Base;
using DesafioTecnicoUnecont.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace DesafioTecnicoUnecont.Infra.Repository.Base
{
    public class RepositoryBase<TEntity> : IRepositoryBase<TEntity> where TEntity : EntityBase
    {
        protected readonly DbSet<TEntity> _dbSet;
        protected readonly AppDbContext _context;
        public RepositoryBase(AppDbContext context)
        {
            _dbSet = context.Set<TEntity>();
            _context = context;
        }

        public virtual async Task AddAsync(TEntity entity)
        {
           await _dbSet.AddAsync(entity);
           await _context.SaveChangesAsync();
           
        }

        public virtual async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException("Não foi possível encontrar a nota fiscal.");
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(TEntity entity)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public virtual async Task<TEntity> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<TEntity> GetByIdReadOnlyAsync(int id)
        {
            return await _dbSet.AsNoTracking().FirstOrDefaultAsync(x=> x.Id == id);
        }

        public virtual async Task UpdateAsync(TEntity entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}

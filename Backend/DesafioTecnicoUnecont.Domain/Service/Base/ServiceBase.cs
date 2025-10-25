using DesafioTecnicoUnecont.Domain.Interface.Repository.Base;
using DesafioTecnicoUnecont.Domain.Interface.Service.Base;

namespace DesafioTecnicoUnecont.Domain.Service.Base
{
    public class ServiceBase<TEntity> : IServiceBase<TEntity> where TEntity : class
    {
        private readonly IRepositoryBase<TEntity> _repository;
        public ServiceBase(IRepositoryBase<TEntity> repository) 
        {
            _repository = repository;
        }

        public virtual async Task<TEntity> AddAsync(TEntity entity)
        {
            await _repository.AddAsync(entity);
            return entity;
        }
        
        public virtual async Task DeleteAsync(int id)
            => await _repository.DeleteAsync(id);

        public virtual async Task DeleteAsync(TEntity id) 
            => await _repository.DeleteAsync(id);

        public virtual async Task<IEnumerable<TEntity>> GetAllAsync() 
            => await _repository.GetAllAsync();

        public virtual async Task<TEntity> GetByIdAsync(int id) 
            => await _repository.GetByIdAsync(id);

        public virtual async Task<TEntity> GetByIdReadOnlyAsync(int id)
            => await _repository.GetByIdReadOnlyAsync(id);

        public virtual async Task<TEntity> UpdateAsync(TEntity entity)
        {
            await _repository.UpdateAsync(entity);
            return entity;
        }
    }
}

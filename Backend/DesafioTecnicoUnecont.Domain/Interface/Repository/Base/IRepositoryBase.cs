
namespace DesafioTecnicoUnecont.Domain.Interface.Repository.Base
{
    public interface IRepositoryBase<T> where T : class
    {
        public Task<T> GetByIdAsync(int id);
        public Task<T> GetByIdReadOnlyAsync(int id);
        public Task<IEnumerable<T>> GetAllAsync();
        public Task AddAsync(T entity);
        public Task UpdateAsync(T entity);
        public Task DeleteAsync(int id);
        public Task DeleteAsync(T id);

    }
}

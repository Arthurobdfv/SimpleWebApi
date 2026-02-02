namespace SimpleWebApi.Infra.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        IQueryable<T> GetAll();
        Task<T?> GetByIdAsync(int id);
        IEnumerable<T> Find(Predicate<T> predicate);
        Task InsertAsync(T item);
        Task DeleteAsync(int id);
        Task SaveAsync();
    }
}

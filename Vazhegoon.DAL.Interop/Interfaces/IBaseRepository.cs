using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Vazhegoon.DAL.Interop.QueryModels;
using Vazhegoon.Infra.Models.Queries;

namespace Vazhegoon.DAL.Interop.Interfaces
{
    public interface IBaseRepository<T>
    {
        IQueryable<T> GetAll();
        Task<IEnumerable<T>> GetAllAsync();

        Task<IEnumerable<T>> GetAllWithIncludeAsync(params string[] filedsToInclude);

        Task<QueryResult<T>> GetAllAsync(Query query);
        IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression);
        T FindById(int id);
        Task<T> FindByIdAsync(int id);
        void Create(T entity);
        Task CreateAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task SaveAsync();
        void Save();

        void Reload(T entity);
        void DeleteAll(IEnumerable<T> entities);
    }
}

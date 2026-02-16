using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Vazhegoon.DAL.Contexts;
using Vazhegoon.DAL.Interop.Interfaces;
using Vazhegoon.DAL.Interop.QueryModels;
using Vazhegoon.Infra.Models.Queries;

namespace Vazhegoon.DAL.Infra
{
    public abstract class BaseRepository<T> : IBaseRepository<T> where T : class, new()
    {
        protected readonly VazhegoonDbContext _context;
        private readonly IUnitOfWork _unitOfWork;

        public BaseRepository(VazhegoonDbContext context, IUnitOfWork unitOfWork)
        {
            _context = context;
            _unitOfWork = unitOfWork;
        }
        public void Reload(T entity)
        {
            this._context.Entry<T>(entity).Reload();
        }
        public IQueryable<T> GetAll()
        {
            return this._context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await this._context.Set<T>().AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllWithIncludeAsync(params string[] filedsToInclude)
        {
            var query = this._context.Set<T>().AsNoTracking();
            foreach (var item in filedsToInclude)
            {
                query = query.Include(item);
            }
            return await query.ToListAsync();
        }

        /// <summary>
        /// Get All By Pagination
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<QueryResult<T>> GetAllAsync(Query query)
        {
            var queryable = this._context.Set<T>();
            return new QueryResult<T>
            {
                Items = await this._context.Set<T>().Skip((query.Page - query.ItemsPerPage) * query.ItemsPerPage)
                                                   .Take(query.ItemsPerPage)
                                                   .ToListAsync(),
                TotalItems = queryable.Count(),
            };
        }

        public IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression)
        {
            return this._context.Set<T>()
                .Where(expression);
        }

        public void Create(T entity)
        {
            this._context.Set<T>().Add(entity);
        }
        public async Task CreateAsync(T entity)
        {
            await this._context.Set<T>().AddAsync(entity);
        }

        public void Update(T entity)
        {
            this._context.Set<T>().Update(entity);
        }

        public void Delete(T entity)
        {
            this._context.Set<T>().Remove(entity);
        }

        public void DeleteAll(IEnumerable<T> entities)
        {
            _context.Set<T>().RemoveRange(entities);
        }

        public async Task SaveAsync()
        {
            await _unitOfWork.CompleteAsync();
        }

        public T FindById(int id)
        {
            return this._context.Set<T>().Find(id);
        }
        public async Task<T> FindByIdAsync(int id)
        {
            var ent = await this._context.Set<T>().FindAsync(id);
            return ent ?? new T();
        }

        public void Save()
        {
            _unitOfWork.Complete();
        }
    }
}

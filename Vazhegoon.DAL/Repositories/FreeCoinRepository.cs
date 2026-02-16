using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using Vazhegoon.DAL.Contexts;
using Vazhegoon.DAL.Infra;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.DAL.Interop.Interfaces;

namespace Vazhegoon.DAL.Repositories
{
    public class FreeCoinRepository : BaseRepository<TblFreeCoin>, IFreeCoinRepository
    {
        public FreeCoinRepository(VazhegoonDbContext context, IUnitOfWork unitOfWork) : base(context, unitOfWork)
        {
        }
        public IQueryable<TblUserFreeCoin> GetUserFreeCoin(Expression<Func<TblUserFreeCoin, bool>> expression = null)
        {
            if (expression != null)
                return _context.TblUserFreeCoin.Where(expression);
            else
                return _context.TblUserFreeCoin;
        }

        public void CreateUserFreeCoin(TblUserFreeCoin entity)
        {
            _context.Set<TblUserFreeCoin>().Add(entity);
        }
    }
}

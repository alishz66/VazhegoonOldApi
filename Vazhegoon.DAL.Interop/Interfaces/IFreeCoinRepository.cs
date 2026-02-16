using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using Vazhegoon.DAL.Interop.Entities;

namespace Vazhegoon.DAL.Interop.Interfaces
{
    public interface IFreeCoinRepository : IBaseRepository<TblFreeCoin>
    {
        IQueryable<TblUserFreeCoin> GetUserFreeCoin(Expression<Func<TblUserFreeCoin, bool>> expression = null);
        void CreateUserFreeCoin(TblUserFreeCoin entity);
    }
}

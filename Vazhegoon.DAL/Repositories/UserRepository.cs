using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vazhegoon.DAL.Contexts;
using Vazhegoon.DAL.Infra;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.DAL.Interop.Interfaces;

namespace Vazhegoon.DAL.Repositories
{
    public class UserRepository : BaseRepository<TblUser>, IUserRepository
    {
        public UserRepository(VazhegoonDbContext context, IUnitOfWork unitOfWork) : base(context, unitOfWork)
        {
        }

        public TblUser FindByUserName(string userName)
        {
            return this._context.Set<TblUser>().SingleOrDefault(u => u.UserName == userName);
        }

        public bool AnyUserName(string userName)
        {
            return this._context.Set<TblUser>().Any(u => u.UserName == userName);
        }

        public async Task<TblUser> FindByUserNameAsync(string userName)
        {
            return await _context.Set<TblUser>().SingleOrDefaultAsync(u => u.UserName == userName);
        }

        public async Task<vwUserGameStatistics> GetUserStatistics(int id)
        {
            return await _context.vwUserGameStatistics.SingleOrDefaultAsync(u => u.ID == id);
        }
    }
}

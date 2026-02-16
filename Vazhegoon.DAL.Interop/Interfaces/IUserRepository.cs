using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.DAL.Interop.Interfaces;

namespace Vazhegoon.DAL.Interop.Interfaces
{
    public interface IUserRepository : IBaseRepository<TblUser>
    {
        TblUser FindByUserName(string userName);
        Task<TblUser> FindByUserNameAsync(string userName);
        bool AnyUserName(string userName);
    }
}

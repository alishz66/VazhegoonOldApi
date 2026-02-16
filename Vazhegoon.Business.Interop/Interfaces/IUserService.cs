using Vazhegoon.Business.Interop.Interfaces;
using Vazhegoon.Business.Interop.Models;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.Infra.Communication;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Vazhegoon.Business.Interop.Interfaces
{
    public interface IUserService : IBaseService<TblUser, UserModel>
    {
        CRUDResponse<UserModel> Authenticate(string username, string password);
        int getUserCoins(int userId);

        int GetBotDifficulty(int botId);
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using Vazhegoon.Business.Interop.Models;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.Infra.Communication;

namespace Vazhegoon.Business.Interop.Interfaces
{
    public interface IBotService : IBaseService<TblUser, UserModel>
    {
        TblUser FindRandomIdleBot();
    }
}

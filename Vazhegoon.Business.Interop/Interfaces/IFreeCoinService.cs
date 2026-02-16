using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using Vazhegoon.Business.Interop.Models;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.Infra.Communication;

namespace Vazhegoon.Business.Interop.Interfaces
{
    public interface IFreeCoinService : IBaseService<TblFreeCoin, FreeCoinModel>
    {
        int GetUserFreeCoinChooseCount(int userId);
        List<int> GetFreeCoinChoices();
        BoolResponse GetFreeCoin(int userId, int coin);
    }
}

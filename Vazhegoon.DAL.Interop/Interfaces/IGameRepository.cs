using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using Vazhegoon.DAL.Interop.Entities;

namespace Vazhegoon.DAL.Interop.Interfaces
{
    public interface IGameRepository : IBaseRepository<TblGameRequest>
    {
        TblGameType GetGameType(int id);
        IEnumerable<TblGameType> GetGameTypes();
        IQueryable<vwGameRequest> GetVwGameRequest(Expression<Func<vwGameRequest, bool>> expression = null);
        IEnumerable<TblKnockoutTournoment> GetKnockoutTournoments();
        TblGameWord GetGameWord(int gameId);
        IQueryable<vwUserGameStatistics> GetvwUserGameStatistic(Expression<Func<vwUserGameStatistics, bool>> expression = null);
    }
}

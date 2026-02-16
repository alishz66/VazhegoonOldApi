using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Vazhegoon.DAL.Contexts;
using Vazhegoon.DAL.Infra;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.DAL.Interop.Interfaces;

namespace Vazhegoon.DAL.Repositories
{
    public class GameRepository : BaseRepository<TblGameRequest>, IGameRepository
    {
        public GameRepository(VazhegoonDbContext context, IUnitOfWork unitOfWork) : base(context, unitOfWork)
        {
        }

        public TblGameType GetGameType(int id)
        {
            return _context.Set<TblGameType>().Find(id);
        }

        public TblGameWord GetGameWord(int gameId)
        {
            return _context.Set<TblGameWord>().AsNoTracking().SingleOrDefault(x => x.GameRequestID == gameId);
        }

        public IEnumerable<TblGameType> GetGameTypes()
        {
            return _context.Set<TblGameType>();
        }

        public IEnumerable<TblKnockoutTournoment> GetKnockoutTournoments()
        {
            return _context.Set<TblKnockoutTournoment>().Include(x => x.TblTournomentRound).ThenInclude(x=>x.First().TblTRoundPlan);
        }

        public IQueryable<vwGameRequest> GetVwGameRequest(Expression<Func<vwGameRequest, bool>> expression = null)
        {
            if (expression != null)
                return _context.vwGameRequest.Where(expression);
            else
                return _context.vwGameRequest;
        }

        public IQueryable<vwUserGameStatistics> GetvwUserGameStatistic(Expression<Func<vwUserGameStatistics, bool>> expression = null)
        {
            if (expression != null)
                return _context.vwUserGameStatistics.Where(expression);
            else
                return _context.vwUserGameStatistics;
        }
    }
}

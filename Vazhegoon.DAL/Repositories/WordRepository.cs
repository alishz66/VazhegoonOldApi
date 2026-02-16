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
    public class WordRepository : BaseRepository<TblWord>, IWordRepository
    {
        public WordRepository(VazhegoonDbContext context, IUnitOfWork unitOfWork) : base(context, unitOfWork)
        {
        }

        public List<TblWord> GetRelatedWord(string word)
        {
            return _context.TblWord.FromSqlRaw($"FindRelatedWord {word}").ToList();
        }

        public IQueryable<vwWord> GetVwWords(Expression<Func<vwWord, bool>> expression = null)
        {
            if (expression != null)
                return _context.vwWord.Where(expression);
            else
                return this._context.vwWord;
        }
    }
}

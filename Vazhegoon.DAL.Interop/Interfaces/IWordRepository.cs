using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using Vazhegoon.DAL.Interop.Entities;

namespace Vazhegoon.DAL.Interop.Interfaces
{
    public interface IWordRepository : IBaseRepository<TblWord>
    {
        IQueryable<vwWord> GetVwWords(Expression<Func<vwWord, bool>> expression = null);
        List<TblWord> GetRelatedWord(string word);
    }
}

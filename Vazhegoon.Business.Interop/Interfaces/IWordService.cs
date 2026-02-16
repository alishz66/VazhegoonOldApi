using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using Vazhegoon.Business.Interop.Models;
using Vazhegoon.DAL.Interop.Entities;

namespace Vazhegoon.Business.Interop.Interfaces
{
    public interface IWordService : IBaseService<TblWord, WordModel>
    {
        IQueryable<vwWord> GetVwWord(Expression<Func<vwWord, bool>> expression = null);
        List<TblWord> GetRelatedWord(string word);
        List<WordQuantity> GetWordCountsWithLetter(int largestWordLength, int gameWordCount, string word, List<TblWord> relWords);
        List<WordQuantity> GetWordForFullWordGame(int largestWordLength, int gameWordCount, string word, List<TblWord> relWords);
    }
}

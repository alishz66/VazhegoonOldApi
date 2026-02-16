using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using AutoMapper;
using LoggerService.Interfaces;
using Vazhegoon.Business.Interop.Interfaces;
using Vazhegoon.Business.Interop.Models;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.DAL.Interop.Interfaces;
using Vazhegoon.Infra.Communication;

namespace Vazhegoon.Business.Services
{
    public class WordService : BaseService<TblWord, WordModel>, IWordService
    {
        private readonly object lockCreateGame = new object();
        private ILoggerManager _logger;
        private new readonly IMapper _mapper;
        private new readonly IUnitOfWork _unitOfWork;
        private IWordRepository _wordRepository;
        public WordService(IWordRepository wordRepository, IMapper mapper, IUnitOfWork unitOfWork, ILoggerManager loggerManager = null)
            : base(wordRepository, mapper, unitOfWork)
        {
            if (loggerManager != null)
                _logger = loggerManager;
            _wordRepository = wordRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public IQueryable<vwWord> GetVwWord(Expression<Func<vwWord, bool>> expression = null)
        {
            return _wordRepository.GetVwWords(expression);
        }

        public List<TblWord> GetRelatedWord(string word)
        {
            var relWords = _wordRepository.GetRelatedWord(word).ToList();
            relWords.Remove(relWords.SingleOrDefault(c => c.Word == word));
            return relWords;
        }

        public List<WordQuantity> GetWordCountsWithLetter(int largestWordLength, int gameWordCount, string word, List<TblWord> relWords)
        {
            var lst = new List<WordQuantity>();

            for (int i = 3; i <= largestWordLength; i++)
            {
                lst.Add(new WordQuantity() { Count = relWords.Where(c => c.Length == i).Count(), WordLength = i });
            }
            var total = lst.Sum(s => s.Count);
            foreach (var item in lst)
            {
                item.Percent = Convert.ToInt32(item.Count * 100 / total);
                item.PlanCount = (int)Math.Round(Decimal.Divide(gameWordCount * item.Percent, 100), 0, MidpointRounding.AwayFromZero);
                if (item.PlanCount == 0 && item.Count > 0)
                {
                    item.PlanCount = 1;
                }
            }
            while (lst.Sum(s => s.PlanCount) > gameWordCount)
            {
                if (lst.SingleOrDefault(l => l.WordLength == 3).PlanCount > 0)
                {
                    lst.SingleOrDefault(l => l.WordLength == 3).PlanCount--;
                }
                else
                {
                    lst.SingleOrDefault(l => l.WordLength == 4).PlanCount--;
                }
            }
            foreach (var item in lst)
            {
                item.Words = new List<string>();
                var sw = relWords.Where(r => r.Length == item.WordLength).ToList();
                for (int j = 0; j < item.PlanCount; j++)
                {
                    var rnd = new Random();
                    var w = sw[rnd.Next(sw.Count())].Word;
                    item.Words.Add(w);
                    sw.Remove(sw.SingleOrDefault(s => s.Word == w));
                }
            }
            lst.SingleOrDefault(s => s.WordLength == largestWordLength).Words.Add(word);
            lst.SingleOrDefault(s => s.WordLength == largestWordLength).PlanCount++;
            #region increase word chooseCount
            foreach (var wq in lst)
            {
                foreach (var item in wq.Words)
                {
                    _wordRepository.FindByCondition(w => w.Word == item).SingleOrDefault().ChooseCount++;
                }
            }
            _wordRepository.FindByCondition(w => w.Word == word).SingleOrDefault().ChooseCount++;
            _wordRepository.Save();
            #endregion
            return lst;
        }

        public List<WordQuantity> GetWordForFullWordGame(int largestWordLength, int gameWordCount, string word, List<TblWord> relWords)
        {
            var lst = new List<WordQuantity>();

            for (int i = 3; i <= largestWordLength; i++)
            {
                lst.Add(new WordQuantity()
                {
                    Count = relWords.Where(c => c.Length == i).Count(),
                    WordLength = i,
                    PlanCount = relWords.Where(c => c.Length == i).Count(),
                    Percent = 0
                });
            }
            foreach (var item in lst)
            {
                item.Words = new List<string>();
                var sw = relWords.Where(r => r.Length == item.WordLength).ToList();
                for (int j = 0; j < item.PlanCount; j++)
                {
                    var rnd = new Random();
                    var w = sw[rnd.Next(sw.Count())].Word;
                    item.Words.Add(w);
                    sw.Remove(sw.SingleOrDefault(s => s.Word == w));
                }
            }
            lst.SingleOrDefault(s => s.WordLength == largestWordLength).Words.Add(word);
            lst.SingleOrDefault(s => s.WordLength == largestWordLength).PlanCount++;
            #region increase word chooseCount
            foreach (var wq in lst)
            {
                foreach (var item in wq.Words)
                {
                    _wordRepository.FindByCondition(w => w.Word == item).SingleOrDefault().ChooseCount++;
                }
            }
            _wordRepository.FindByCondition(w => w.Word == word).SingleOrDefault().ChooseCount++;
            _wordRepository.Save();
            #endregion
            return lst;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Business.Interop.Models
{
    public class WordGuessResultModel
    {
        public bool IsTrueGuess { get; set; }
        public int UserCoin { get; set; }
        public bool IsExtWord { get; set; }
        public int ExtWordCount { get; set; }
        public int UserScore { get; set; }
        public int OppScore { get; set; }
        public bool IsEnd { get; set; }
        public List<GameWord> UserWords { get; set; }
        public List<GameWord> OppWords { get; set; }
        public double SecToEnd { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblGameType
    {
        public int ID { get; set; }
        public int GamePrice { get; set; }
        public int GameTime { get; set; }
        public int GameReward { get; set; }
        public int MinWordCount { get; set; }
        public int MaxWordCount { get; set; }
        public int HelpCount { get; set; }
        public int HelpPrice { get; set; }
        public int GameWinPoint { get; set; }
        public int GameDrawPoint { get; set; }
        public int GameLosePoint { get; set; }
        public int MinLetterCount { get; set; }
        public int ExtraWordCoin { get; set; }
        public int? TournomentID { get; set; }
    }
}

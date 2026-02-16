using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblGameWord
    {
        public int ID { get; set; }
        public int WordCount { get; set; }
        public int LetterCount { get; set; }
        [Required]
        public string Words { get; set; }
        public int GameRequestID { get; set; }
        public int TotalScore { get; set; }
        [Required]
        public string GamePlanWordCount { get; set; }
        [Required]
        public string WordsNotInGame { get; set; }

        [ForeignKey("GameRequestID")]
        [InverseProperty("TblGameWord")]
        public virtual TblGameRequest GameRequest { get; set; }
    }
}

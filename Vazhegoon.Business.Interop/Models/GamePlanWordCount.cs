using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Business.Interop.Models
{
    public class GamePlanWordCount
    {
        public int LetterCount { get; set; }
        public int WordCount { get; set; }
        public List<int> WIDs { get; set; }
        public int RemainWordCount { get; set; }
    }
}

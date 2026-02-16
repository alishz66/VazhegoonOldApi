using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Business.Interop.Models
{
    public class WordQuantity
    {
        public int WordLength { get; set; }
        public int Count { get; set; }
        public int Percent { get; set; }
        public int PlanCount { get; set; }
        public List<string> Words { get; set; }
    }
}

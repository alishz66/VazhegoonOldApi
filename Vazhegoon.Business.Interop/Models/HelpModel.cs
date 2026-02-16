using System;
using System.Collections.Generic;
using System.Text;
using Vazhegoon.Business.Interop.Enums;

namespace Vazhegoon.Business.Interop.Models
{
    public class HelpModel
    {
        public HelpTypeEnum HelpType { get; set; }
        public List<LetterIndexModel> LetterIndexes { get; set; }
        public int ID { get; set; }
        public string Word { get; set; }
        public int WLength { get; set; }

    }
}

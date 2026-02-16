using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.DAL.Interop.Entities
{
    public class vwWord
    {
        public int RowNumber { get; set; }
        public int ID { get; set; }
        public string Word { get; set; }
        public byte Length { get; set; }
        public int ChooseCount { get; set; }
    }
}

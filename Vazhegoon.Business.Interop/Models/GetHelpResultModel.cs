using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Business.Interop.Models
{
    public class GetHelpResultModel
    {
        public int HelpCount { get; set; }
        public string HelpContent { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int UserCoin { get; set; }
    }
}

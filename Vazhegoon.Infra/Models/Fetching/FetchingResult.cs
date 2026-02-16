using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Infra.Models.Fetching
{
    public class FetchingResult
    {
        public IList Items { get; set; }
        public int TotalRows { get; set; }
    }
}

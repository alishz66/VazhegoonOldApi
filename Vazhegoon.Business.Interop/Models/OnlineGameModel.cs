using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Business.Interop.Models
{
    public class OnlineGameModel
    {
        public bool HasActiveGame { get; set; }
        public string Message { get; set; }
        public CreatedGameModel ActiveGame { get; set; }
        public ActiveTournomentModel ActiveTournoment { get; set; }
    }
}

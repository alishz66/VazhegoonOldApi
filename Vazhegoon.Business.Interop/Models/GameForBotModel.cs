using System;
using System.Collections.Generic;
using System.Text;
using Vazhegoon.DAL.Interop.Entities;

namespace Vazhegoon.Business.Interop.Models
{
    public class GameForBotModel
    {
        public List<GameWord> Words { get; set; }
        public List<string> Letters { get; set; }
        public TblGameType GameType { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Infra.Models.GameHub
{
    public class UpdateGameScoreModel
    {
        public string word { get; set; }
        public int oppPoint { get; set; }
        public int userPoint { get; set; }
        public bool isEnd { get; set; }
        public int wid { get; set; }
    }
}

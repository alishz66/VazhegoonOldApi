using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Business.Interop.Models
{
    public class CreatedGameModel
    {
        public int GameRequestID { get; set; }
        public Array Letters { get; set; }
        //public List<GameWord> Words { get; set; }
        public List<GamePlanWordCount> GamePlan { get; set; }
        public int UserScore { get; set; }
        public int OppScore { get; set; }
        public List<GameWord> UserWords { get; set; }
        public List<GameWord> OppWords { get; set; }
        public bool IsStart { get; set; }
        public DateTime? StartDate { get; set; }
        public string OppFullName { get; set; }
        public string OppUserName { get; set; }
        public double SecToEnd { get; set; }
        public int GameTime { get; set; }
        public int HelpCount { get; set; }
        public int GameScore { get; set; }
        public int HelpPrice { get; set; }
        public List<string> AllWW { get; set; }
    }
}

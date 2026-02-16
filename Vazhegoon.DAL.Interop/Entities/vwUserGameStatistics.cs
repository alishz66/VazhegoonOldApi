using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.DAL.Interop.Entities
{
    public class vwUserGameStatistics
    {
        public long Rank { get; set; }
        public int ID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? RegisterDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public string Mobile { get; set; }
        public int Coin { get; set; }
        public int GameCount { get; set; }
        public int WinCount { get; set; }
        public int LoseCount { get; set; }
        public int DrawCount { get; set; }
        public int WinPoint { get; set; }
        public int ScorePoint { get; set; }
        public List<vwGameRequest> LastGames { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.DAL.Interop.Entities
{
    public class vwGameRequest
    {
        public string HostFullName { get; set; }

        public string HostUserName { get; set; }

        public string GuestFullName { get; set; }

        public string GuestUserName { get; set; }

        public int ID { get; set; }

        public int HostUserID { get; set; }

        public DateTime RequestDate { get; set; }

        public int? GuestUserID { get; set; }

        public DateTime? StartDate { get; set; }

        public bool IsEnd { get; set; }

        public DateTime? EndDate { get; set; }

        public int HScore { get; set; }

        public int GScore { get; set; }

        public string HostWords { get; set; }

        public string GuestWords { get; set; }

        public int? WinnerUserID { get; set; }

        public int? HostLetHelpCount { get; set; }

        public int? GuestLetHelpCount { get; set; }

        public int GameType { get; set; }

        public int GamePrice { get; set; }

        public int GameTime { get; set; }

        public int GameReward { get; set; }

        public int HelpCount { get; set; }

        public int HelpPrice { get; set; }

        public int GameWinPoint { get; set; }

        public int GameDrawPoint { get; set; }

        public int GameLosePoint { get; set; }

        public int? LeaverID { get; set; }
        public TblGameWord GameWords { get; set; }
    }
}

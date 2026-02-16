using System;
using System.Collections.Generic;
using System.Text;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.Infra.Models.GameHub;

namespace Vazhegoon.Common
{
    public static class Statics
    {
        public static List<OnlineUserGame> OnlineUserGames { get; set; }
        public static List<OnlineUserGame> OnlineUserRequestedGames { get; set; }

        public static List<TblGameRequest> CurrentGameReqests { get; set; }
    }
}

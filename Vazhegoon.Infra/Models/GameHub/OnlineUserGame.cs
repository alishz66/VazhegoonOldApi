using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Infra.Models.GameHub
{
    public class OnlineUserGame
    {
        public string UserId { get; set; }
        public string SConnectionId { get; set; }
        public string GameRequestId { get; set; }
        public bool IsAndroidClient { get; set; }
    }
}

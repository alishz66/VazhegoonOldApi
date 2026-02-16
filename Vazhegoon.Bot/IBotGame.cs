using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Bot
{
    public interface IBotGame
    {
        void Start(string gameId, string botId);
    }
}

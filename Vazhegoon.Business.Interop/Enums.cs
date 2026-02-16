using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Business.Interop.Enums
{
    public enum CancelGameType
    {
        WinnerLeft = 1,
        LooserLeft = 2,
        CancelBeforeStart = 3,
        NotCanceled = 4,
        BothCanceledAndEndGame = 5
    }

    public enum HelpTypeEnum
    {
        LetterHelp = 1,
        SuperPack = 2,
        MegaPack = 3
    }
}

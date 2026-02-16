using System;
using System.Collections.Generic;
using System.Text;
using Vazhegoon.Business.Interop.Models;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.Infra.Communication;

namespace Vazhegoon.Business.Interop.Interfaces
{
    public interface IGameService : IBaseService<TblGameRequest, CreatedGameModel>
    {
        BoolResponse CreateGame(int hostUserId, int gameTypeId, int failtry = 0);
        bool HasActiveGame(int userId);
        CreatedGameModel GetUserActiveGame(int userId);
        TblGameType GetGameType(int typeId);
        bool CheckGameIsReady(string gameId);
        bool ConnectToActiveGame(int userId, TblGameType gameType, bool isBot);
        CancelGameModel CancelGame(int userId, int gameId);
        GetHelpResultModel GetHelp(int userId, int gameId, bool isRead);
        WordGuessResultModel GuessWord(int userId, int gameId, string word);
        GameForBotModel GetGameForBot(int gameId);
        vwUserGameStatistics GetUserGameStatistic(int userId);
        List<vwUserGameStatistics> GetUserRank(int currentPage = 1, int pageSize = 10);
        int GetRankListTotalPageCount(decimal pSize);
    }
}

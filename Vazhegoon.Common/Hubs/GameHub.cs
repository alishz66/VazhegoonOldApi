using LoggerService.Interfaces;
using Microsoft.AspNetCore.SignalR;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vazhegoon.Business.Interop.Interfaces;
using Vazhegoon.Infra.Models.GameHub;

namespace Vazhegoon.Common.Hubs
{
   
    public class GameHub : Hub
    {
        public override Task OnConnectedAsync()
        {
            return base.OnConnectedAsync();
        }
        ILoggerManager _logger;
        IGameService _gameService;
        public GameHub(ILoggerManager logger, IGameService gameService)
        {
            _logger = logger;
            _gameService = gameService;
        }
        public override Task OnDisconnectedAsync(Exception exception)
        {
            if (Statics.OnlineUserRequestedGames.Any(u => u.SConnectionId == Context.ConnectionId))
            {
                Statics.OnlineUserRequestedGames.Remove(Statics.OnlineUserRequestedGames.FirstOrDefault(u => u.SConnectionId == Context.ConnectionId));
            }
            return base.OnDisconnectedAsync(exception);
        }
        internal static readonly object lockObj = new object();
        internal static readonly object startGameLockObj = new object();
        public void UpdateGameScore(UpdateGameScoreModel model)
        {
            var lgString = "1-EnterUpdateGameScore: \n\r" + "conId : " + Context.ConnectionId + " - word : " + model.word + " - wid : " + model.wid + " - oppPoint : " + model.oppPoint + " - userPoint : " + model.userPoint + " - isEnd : " + model.isEnd + "\n\r";
            try
            {
                var curUser = Statics.OnlineUserGames.FirstOrDefault(u => u.SConnectionId == Context.ConnectionId);
                if (curUser != null)
                {
                    lgString += "2-Current User Found : \n\r userId : " + curUser.UserId + " - IsAndroid : " + curUser.IsAndroidClient + "\n\r";
                }
                if (Statics.OnlineUserGames.Any(u => u.GameRequestId == curUser.GameRequestId && u.UserId != curUser.UserId))
                {
                    var opp = Statics.OnlineUserGames.FirstOrDefault(u => u.GameRequestId == curUser.GameRequestId && u.UserId != curUser.UserId);
                    lgString += "3-OppUser Found : \n\r userId : " + opp.UserId + " - IsAndroid : " + opp.IsAndroidClient + "\n\r";

                    Clients.Client(opp.SConnectionId).SendAsync("clientUPGameScore", model);
                    lgString += "4-call clientUPGameStore \n\r";
                }
            }
            catch (Exception ex)
            {
                lgString += "Error : \n\r " + ex.Message + "\n\r";
            }
            finally
            {
                _logger.LogGameHub("UpdateGameScore", lgString);
            }
        }

        public void StartGame(string gameId)
        {
            lock (startGameLockObj)
            {
                var curUser = Statics.OnlineUserRequestedGames.FirstOrDefault(u => u.SConnectionId == Context.ConnectionId);
                if (Statics.OnlineUserRequestedGames.Any(u => u.GameRequestId == gameId && u.UserId != curUser.UserId))
                {
                    var opp = Statics.OnlineUserRequestedGames.FirstOrDefault(u => u.GameRequestId == gameId && u.UserId != curUser.UserId);
                    Clients.Client(opp.SConnectionId).SendAsync("clStartGame");
                }
            }
        }

        public void EndGameAndDisconnect(string userId, string gameId)
        {
            if (Statics.OnlineUserGames.Any(u => u.UserId == userId && u.GameRequestId == gameId))
            {
                Statics.OnlineUserGames.RemoveAll(u => u.UserId == userId && u.GameRequestId == gameId);
            }
        }
        public void RegisterUser(string userId, string gameId)
        {
            lock (lockObj)
            {
                if (Statics.OnlineUserGames.Any(u => u.UserId == userId && u.GameRequestId == gameId))
                {
                    Statics.OnlineUserGames.Remove(Statics.OnlineUserGames.FirstOrDefault(u => u.UserId == userId && u.GameRequestId == gameId));
                }

                Statics.OnlineUserGames.Add(new OnlineUserGame()
                {
                    GameRequestId = gameId,
                    SConnectionId = Context.ConnectionId,
                    UserId = userId,
                    IsAndroidClient = false
                });
                if (!Statics.OnlineUserGames.Any(u => u.GameRequestId == gameId && u.UserId != userId))
                {
                    if (!_gameService.CheckGameIsReady(gameId))
                    {
                        Clients.Client(Context.ConnectionId).SendAsync("oppNotReady");
                    }
                }
                else
                {
                    var opp = Statics.OnlineUserGames.FirstOrDefault(u => u.GameRequestId == gameId && u.UserId != userId);
                    Clients.Client(opp.SConnectionId).SendAsync("oppIsReady");
                }
            }
        }

        public void RegisterUserAndroid(string userId, string gameId)
        {
            lock (lockObj)
            {
                if (Statics.OnlineUserGames.Any(u => u.UserId == userId && u.GameRequestId == gameId))
                {
                    Statics.OnlineUserGames.Remove(Statics.OnlineUserGames.FirstOrDefault(u => u.UserId == userId && u.GameRequestId == gameId));
                }

                Statics.OnlineUserGames.Add(new OnlineUserGame()
                {
                    GameRequestId = gameId,
                    SConnectionId = Context.ConnectionId,
                    UserId = userId,
                    IsAndroidClient = true
                });
                if (!Statics.OnlineUserGames.Any(u => u.GameRequestId == gameId && u.UserId != userId))
                {
                    if (!_gameService.CheckGameIsReady(gameId))
                    {
                        Clients.Client(Context.ConnectionId).SendAsync("oppNotReady");
                    }
                }
                else
                {
                    var opp = Statics.OnlineUserGames.FirstOrDefault(u => u.GameRequestId == gameId && u.UserId != userId);
                    Clients.Client(opp.SConnectionId).SendAsync("oppIsReady");
                }
            }
        }

        public void RegisterUserRq(string userId, string gameId)
        {
            lock (lockObj)
            {
                if (Statics.OnlineUserRequestedGames.Any(u => u.UserId == userId && u.GameRequestId == gameId))
                {
                    Statics.OnlineUserRequestedGames.Remove(Statics.OnlineUserRequestedGames.FirstOrDefault(u => u.UserId == userId && u.GameRequestId == gameId));
                }

                Statics.OnlineUserRequestedGames.Add(new OnlineUserGame()
                {
                    GameRequestId = gameId,
                    SConnectionId = Context.ConnectionId,
                    UserId = userId
                });
            }
        }
    }
}

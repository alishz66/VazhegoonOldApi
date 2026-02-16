using LoggerService.Infra;
using LoggerService.Interfaces;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Vazhegoon.Business.Interop.Interfaces;
using Vazhegoon.Business.Services;
using Vazhegoon.Common;
using Vazhegoon.Common.Hubs;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.Infra.Models.GameHub;

namespace Vazhegoon.Bot
{    
    public class BotHelper : IBotHelper
    {
        private ILoggerManager _logger;
        private IBotService _botService;
        private IGameService _gameService;
        private IHubContext<GameHub> _hubContext;
        IServiceProvider _serviceProvider;


        private static readonly object botConnectToUser = new object();

        public BotHelper(IServiceProvider serviceProvider, IBotService botService, IGameService gameService, ILoggerManager loggerManager, IHubContext<GameHub> hubContext)
        {
            _logger = loggerManager;
            _botService = botService;
            _hubContext = hubContext;
            _gameService = gameService;
            _serviceProvider = serviceProvider;
            //_botService = new BotService();
            Statics.CurrentGameReqests = new List<TblGameRequest>();
            Thread thread = new Thread(new ThreadStart(BotStart));
            thread.Start();
        }
        public void BotStart()
        {
            try
            {
                var autoEvent = new AutoResetEvent(false);
                //Timer timer = new Timer(CheckGameRequest, autoEvent, 1000, 15000);
                System.Timers.Timer timer = new System.Timers.Timer(7000);

                timer.Enabled = true;
                timer.Elapsed += Timer_Elapsed;
                timer.Start();
            }
            catch (Exception ex)
            {
                _logger.LogBot("BotStart", ex.Message);
            }
        }
        private void Timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            //AutoResetEvent autoEvent = (AutoResetEvent)stateInfo;
            try
            {
                lock (botConnectToUser)
                {
                    if (Statics.CurrentGameReqests.Any(g => DateTime.Now.Subtract(g.RequestDate).TotalSeconds > 7))
                    {
                        var gm = Statics.CurrentGameReqests.FirstOrDefault(g => DateTime.Now.Subtract(g.RequestDate).TotalSeconds > 7);
                        var randomBot = _botService.FindRandomIdleBot();
                        if (randomBot != null)
                        {
                            var gType = _gameService.GetGameType(gm.GameType);
                            if (_gameService.ConnectToActiveGame(randomBot.ID, gType, true))
                            {
                                Statics.CurrentGameReqests.RemoveAll(g => g.ID == gm.ID);

                                BotConnected(randomBot.ID.ToString(), gm.ID.ToString(), DateTime.Now);
                            }
                        }
                    } 
                }
            }
            catch (Exception ex)
            {
                _logger.LogBot("TryToConnectyActiveGame", ex.Message);
            }
        }

        public void BotConnected(string botId, string gameId, DateTime startDate)
        {
            if (Statics.OnlineUserGames.Any(u => u.UserId == botId && u.GameRequestId == gameId))
            {
                Statics.OnlineUserGames.Remove(Statics.OnlineUserGames.FirstOrDefault(u => u.UserId == botId && u.GameRequestId == gameId));
            }

            Statics.OnlineUserGames.Add(new OnlineUserGame()
            {
                GameRequestId = gameId,
                SConnectionId = botId,
                UserId = botId
            });
            var opp = Statics.OnlineUserRequestedGames.FirstOrDefault(u => u.GameRequestId == gameId);
            try
            {
                if (opp != null)
                {                    
                    _hubContext.Clients.Client(opp.SConnectionId).SendAsync("clStartGame");
                }
            }
            catch (Exception ex)
            {
                _logger.LogBot("Bot_Connected Event", ex.Message);
            }
            CheckUserIsConnect(botId, gameId, startDate);
        }

        private void CheckUserIsConnect(string botId, string gameId, DateTime startDate)
        {            
            try
            {
                var autoEvent = new AutoResetEvent(false);
                //Timer timer = new Timer(CheckGameRequest, autoEvent, 1000, 15000);
                System.Timers.Timer timer = new System.Timers.Timer(3000);

                timer.Enabled = true;
                timer.Elapsed += (sender, e) => CheckTimer_Elapsed(sender, e, botId, gameId, startDate);
                //CheckTimer_Elapsed; 
                timer.Start();
            }
            catch (Exception ex)
            {
                _logger.LogBot("CheckUserIsConnect", ex.Message);
            }
        }

        private void CheckTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e, string botId, string gameId, DateTime startDate)
        {            
            try
            {
                var timer = ((System.Timers.Timer)sender);
                if (DateTime.Now.Subtract(startDate).TotalSeconds > 300)
                {
                    timer.Stop();
                }
                else
                if (Statics.OnlineUserGames.Any(u => u.UserId != botId && u.GameRequestId == gameId))
                {
                    IBotGame botGame = _serviceProvider.CreateScope().ServiceProvider.GetService<IBotGame>();
                    botGame.Start(gameId, botId);
                    timer.Stop();
                }
            }
            catch (Exception ex)
            {
                _logger.LogBot("CheckTimer_Elapsed", ex.Message);
            }
        }

        public static event EventHandler<BotConnectedEventArg> Connected;

        public class BotConnectedEventArg : EventArgs
        {
            public BotConnectedEventArg(string userId, string gameId, DateTime startDate)
            {
                BotId = userId;
                GameId = gameId;
                StartDate = startDate;
            }
            public string BotId { get; set; }
            public string GameId { get; set; }
            public DateTime StartDate { get; set; }
        }
    }
}

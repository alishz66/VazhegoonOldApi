using LoggerService.Interfaces;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Vazhegoon.Business.Interop.Interfaces;
using Vazhegoon.Business.Interop.Models;
using Vazhegoon.Common;
using Vazhegoon.Common.Hubs;
using Vazhegoon.Infra.Models.GameHub;

namespace Vazhegoon.Bot
{
    public class WordsWithTimes
    {
        public string Word { get; set; }
        public double Time { get; set; }
        public bool IsGuessed { get; set; }
    }
    public class BotGame : IBotGame
    {
        public class BotWordGuessedEventArg : EventArgs
        {
            public BotWordGuessedEventArg(WordGuessResultModel gr, int gbotId, int gGameId, string word)
            {
                GuessResult = gr;
                BotId = gbotId;
                GameId = gGameId;
                Word = word;
            }
            public WordGuessResultModel GuessResult { get; set; }
            public int BotId { get; set; }
            public int GameId { get; set; }
            public string Word { get; set; }
        }
        public static event EventHandler<BotWordGuessedEventArg> WordGuessed;

        public static int GameId { get; set; }
        public static int BotId { get; set; }
        public List<WordsWithTimes> Words { get; set; }
        public List<string> Letters { get; set; }
        private IGameService _gameService;
        private IUserService _userService;
        private ILoggerManager _logger;

        private IHubContext<GameHub> _hubContext;

        public List<string> AllPossibleWords { get; set; }
        public BotGame(IGameService gameService, IUserService userService, ILoggerManager loggerManager, IHubContext<GameHub> hubContext)
        {
            _gameService = gameService;
            _logger = loggerManager;
            _userService = userService;
            _hubContext = hubContext;
        }

        public void Start(string gameId, string botId)
        {
            GameId = Convert.ToInt32(gameId);
            BotId = Convert.ToInt32(botId);
            Thread thread = new Thread(new ThreadStart(InitGame));
            thread.Start();
        }

        public void InitGame()
        {
            try
            {
                AllPossibleWords = new List<string>();
                var game = _gameService.GetGameForBot(GameId);
                Words = new List<WordsWithTimes>();
                Letters = game.Letters.OrderBy(x => Guid.NewGuid()).ToList();
                for (int i = 0; i < Letters.Count - 2; i++)
                {
                    foreach (var item in GetPermutations(Letters, Letters.Count - i))
                    {
                        AllPossibleWords.Add(string.Join("", item));
                    }
                }
                var BotDifficulty = _userService.GetBotDifficulty(BotId);
                var rnd = new Random();
                var diffic = BotDifficulty;
                if (BotDifficulty > 80)
                {
                    diffic = rnd.Next(BotDifficulty - 15, BotDifficulty + 5);
                }
                else if (BotDifficulty < 60)
                {
                    diffic = rnd.Next(BotDifficulty - 10, BotDifficulty + 10);
                }
                else
                {
                    diffic = rnd.Next(BotDifficulty - 5, BotDifficulty + 15);
                }
                BotDifficulty = 200 - BotDifficulty;
                var timeTick = (((game.GameType.GameTime * 1000) / 100) * BotDifficulty) / AllPossibleWords.Count;
                AllPossibleWords = AllPossibleWords.OrderBy(a => Guid.NewGuid()).ToList();
                var prevTime = 0;
                for (int i = 0; i < AllPossibleWords.Count; i++)
                {
                    if (game.Words.Any(w => w.Word == AllPossibleWords[i]))
                    {
                        if (prevTime != 0 && ((timeTick * i) - prevTime) < 4000)
                        {
                            var nTime = rnd.Next(4, 10) * 1000;
                            Words.Add(new WordsWithTimes() { Word = AllPossibleWords[i], Time = prevTime + nTime, IsGuessed = false });
                            prevTime = prevTime + nTime;
                        }
                        else
                        {
                            if (i == 0)
                            {
                                Words.Add(new WordsWithTimes() { Word = AllPossibleWords[i], Time = 3000, IsGuessed = false });
                                prevTime = 3000;
                            }
                            else
                            {
                                Words.Add(new WordsWithTimes() { Word = AllPossibleWords[i], Time = timeTick * i, IsGuessed = false });
                                prevTime = timeTick * i;
                            }

                        }

                    }
                }
                Words = Words.OrderBy(w => w.Time).ToList();
                GameStart();
            }
            catch (Exception ex)
            {
                _logger.LogBot("InitGame", ex.Message);
            }
        }



        static IEnumerable<IEnumerable<T>>
GetPermutations<T>(IEnumerable<T> list, int length)
        {
            if (length == 1)
            {
                return list.Select(t => new T[] { t });
            }

            return GetPermutations(list, length - 1)
                .SelectMany(t => list.Where(o => !t.Contains(o)),
                    (t1, t2) => t1.Concat(new T[] { t2 }));
        }

        public void GameStart()
        {
            var t = Words.FirstOrDefault(g => !g.IsGuessed).Time;
            System.Timers.Timer timer = new System.Timers.Timer(t)
            {
                Enabled = true
            };
            timer.Elapsed += Timer_Elapsed;
            timer.Start();
        }

        private void Timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            var prevW = Words.FirstOrDefault(g => !g.IsGuessed);
            var prevTime = prevW.Time;
            var grForLog = new WordGuessResultModel() { ExtWordCount = 565656 };
            try
            {
                var gr = _gameService.GuessWord(BotId, GameId, prevW.Word);
                if (gr != null)
                    grForLog = gr;
                if (gr.IsTrueGuess)
                {
                    var opp = Statics.OnlineUserGames.FirstOrDefault(u => u.GameRequestId == GameId.ToString() && u.UserId != BotId.ToString());
                    var wid = gr.UserWords.SingleOrDefault(w => w.Word == prevW.Word).ID;
                    _hubContext.Clients.Client(opp.SConnectionId).SendAsync("clientUPGameScore", new UpdateGameScoreModel()
                    {
                        isEnd = gr.IsEnd,
                        oppPoint = gr.UserScore,
                        userPoint = gr.OppScore,
                        wid = wid,
                        word = prevW.Word
                    });
                    //remove bot from activeGames when game is ended;                    
                }
                var timer = ((System.Timers.Timer)sender);
                if (gr.IsEnd)
                {
                    Statics.OnlineUserGames.RemoveAll(u => u.GameRequestId == GameId.ToString() && u.UserId == BotId.ToString());
                    timer.Stop();
                }
                Words.FirstOrDefault(g => !g.IsGuessed).IsGuessed = true;
                var newWord = Words.FirstOrDefault(g => !g.IsGuessed);
                if (newWord != null)
                {
                    //timer.Stop();
                    timer.Interval = newWord.Time - prevTime;
                    //timer.Start();
                }
                else
                {
                    timer.Stop();
                }
            }
            catch (Exception ex)
            {
                _logger.LogBot("Timer_Elapsed_GuessWord", ex.Message, new { Word = prevW, GameRequest = grForLog });
            }
        }
    }
}

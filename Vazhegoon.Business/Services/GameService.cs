using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Transactions;
using AutoMapper;
using LoggerService.Interfaces;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Vazhegoon.Business.Interop.Enums;
using Vazhegoon.Business.Interop.Interfaces;
using Vazhegoon.Business.Interop.Models;
using Vazhegoon.Common;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.DAL.Interop.Interfaces;
using Vazhegoon.Infra.Communication;

namespace Vazhegoon.Business.Services
{
    public class GameService : BaseService<TblGameRequest, CreatedGameModel>, IGameService
    {
        private readonly object lockCreateGame = new object();
        private ILoggerManager _logger;
        private new readonly IMapper _mapper;
        private new readonly IUnitOfWork _unitOfWork;
        private IGameRepository _gameRepository;
        private IUserService _userService;
        private IWordService _wordService;
        public GameService(IGameRepository gameRepository, IMapper mapper, IUnitOfWork unitOfWork, IUserService userService, IWordService wordService, ILoggerManager loggerManager = null)
            : base(gameRepository, mapper, unitOfWork)
        {
            if (loggerManager != null)
                _logger = loggerManager;
            _gameRepository = gameRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _userService = userService;
            _wordService = wordService;
        }

        private bool CanPayPrice(int userId, int price)
        {
            var us = _userService.GetById(userId);
            return us.Coin >= price;
        }

        public bool HasActiveGame(int userId)
        {
            return _gameRepository.FindByCondition(g =>
            (g.HostUserID == userId || g.GuestUserID == userId) &&
            (!g.IsEnd && (!g.WinnerUserID.HasValue || (g.WinnerUserID.HasValue && g.LeaverID != userId)))).Any();
        }

        private void TakeUserGamePrice(int userId, int price)
        {
            var us = _userService.GetById(userId);
            if (!us.IsBot)
            {
                us.Coin -= price;
            }
            _userService.SaveAsync(us);
        }

        public bool ConnectToActiveGame(int userId, TblGameType gameType, bool isBot)
        {

            if (_gameRepository.FindByCondition(g => g.HostUserID != userId && !g.GuestUserID.HasValue && !g.StartDate.HasValue && !g.IsEnd && (isBot || g.GameType == gameType.ID)).Any())
            {
                var game = _gameRepository.FindByCondition(g => g.HostUserID != userId && !g.GuestUserID.HasValue && !g.StartDate.HasValue && !g.IsEnd && (isBot || g.GameType == gameType.ID)).FirstOrDefault();
                game.GuestUserID = userId;
                game.StartDate = DateTime.Now;
                game.IsReady = true;
                _gameRepository.Save();
                TakeUserGamePrice(userId, gameType.GamePrice);
                Statics.CurrentGameReqests.RemoveAll(g => g.ID == game.ID);
                return true;
            }
            return false;
        }

        public vwUserGameStatistics GetUserGameStatistic(int userId)
        {

            var res = _gameRepository.GetvwUserGameStatistic(u => u.ID == userId).FirstOrDefault();
            res.LastGames = _gameRepository.GetVwGameRequest(x => (x.HostUserID == userId || x.GuestUserID == userId) && x.IsEnd).OrderByDescending(g => g.ID).Take(10).ToList();
            return res;
        }

        private string GetRandomWordWithLetterNo(int wordLength)
        {
            var c = _wordService.List().Count(w => w.Length == wordLength);
            var rnd = new Random();
            var rndList = new List<int>();
            for (int i = 0; i < 10; i++)
            {
                var nx = rnd.Next(c);
                if (!rndList.Any(r => r == nx))
                {
                    rndList.Add(nx);
                }
                else
                {
                    i = i - 1;
                }
            }
            var rndWords = _wordService.GetVwWord(w => w.Length == wordLength);
            rndWords = rndWords.Where(w => rndList.Contains(w.RowNumber)).OrderBy(x => x.ChooseCount);
            var counter = 0;
            var addCnt = 5;
            var selectList = new List<vwWord>();
            foreach (var item in rndWords.ToList())
            {
                for (int i = 0; i < addCnt; i++)
                {
                    selectList.Add(item);
                }
                counter++;
                if (counter == 2)
                {
                    counter = 0;
                    addCnt--;
                }
            }
            var wordIdx = rnd.Next(selectList.Count);
            return selectList[wordIdx].Word;
        }

        private Tuple<List<WordQuantity>, List<string>> CreateRandomPlan(TblGameType gameType)
        {
            Random rnd = new Random();
            var gameWordCount = rnd.Next(gameType.MinWordCount, gameType.MaxWordCount);
            //gameWordCount = 7;
            var largestWordList = new List<int> { 7, 6, 6, gameType.MinLetterCount, gameType.MinLetterCount, gameType.MinLetterCount };
            int r = rnd.Next(0, largestWordList.Count - 1);
            var largestWordLength = largestWordList[r];
            if (gameType.ID == 6)
            {
                largestWordLength = rnd.Next(5, 8);
            }
            //largestWordLength = 6;
            string largestWord = GetRandomWordWithLetterNo(largestWordLength);
            //largestWord = "اعتراف";
            var relWords = _wordService.GetRelatedWord(largestWord);
            if (gameType.ID != 6)
            {
                if (relWords.Count() < gameWordCount)
                {
                    return CreateRandomPlan(gameType);
                }
                else
                {
                    var rs = _wordService.GetWordCountsWithLetter(largestWordLength, gameWordCount - 1, largestWord, relWords);
                    return Tuple.Create(rs,
                        relWords.Select(rl => rl.Word).ToList());
                }
            }
            else
            {
                if (relWords.Count() < gameType.MinWordCount)
                {
                    return CreateRandomPlan(gameType);
                }
                else
                {
                    var rs = _wordService.GetWordForFullWordGame(largestWordLength, gameWordCount - 1, largestWord, relWords);
                    return Tuple.Create(rs,
                        relWords.Select(rl => rl.Word).ToList());
                }
            }
        }

        public BoolResponse CreateGame(int hostUserId, int gameTypeId, int failtry = 0)
        {
            lock (lockCreateGame)
            {
                try
                {
                    var gType = _gameRepository.GetGameType(gameTypeId);
                    if (gType == null)
                    {
                        return new BoolResponse(false, "نوع بازی صحیح نمی باشد.");
                    }
                    if (!CanPayPrice(hostUserId, gType.GamePrice))
                    {
                        return new BoolResponse(false, "شما سکه کافی برای شروع بازی ندارید.");//{ IsSuccess = false, Message = "شما سکه کافی برای شروع بازی ندارید." };
                    }
                    if (HasActiveGame(hostUserId))
                    {
                        return new BoolResponse(false, "شما یک بازی فعال دارید");// { IsSuccess = false, Message =  };
                    }
                    if (ConnectToActiveGame(hostUserId, gType, false))
                    {
                        return new BoolResponse();
                    }
                    var wq = CreateRandomPlan(gType);
                    List<GamePlanWordCount> returnGp = new List<GamePlanWordCount>();
                    var wrList = new List<GameWord>();
                    var idCounter = 1;
                    wq.Item2.RemoveAll(x => x.Length < 3);
                    foreach (var wr in wq.Item1)
                    {
                        List<int> wids = new List<int>();
                        foreach (var item in wr.Words)
                        {
                            wrList.Add(new GameWord() { ID = idCounter, Word = item });
                            wq.Item2.Remove(item);
                            wids.Add(idCounter);
                            idCounter++;
                        }
                        returnGp.Add(new GamePlanWordCount()
                        {
                            LetterCount = wr.WordLength,
                            WordCount = wr.PlanCount,
                            WIDs = wids
                        });
                    }
                    TblGameRequest gr = new TblGameRequest();
                    gr.RequestDate = DateTime.Now;
                    //gr.StartDate = DateTime.Now;
                    gr.GameType = gameTypeId;
                    gr.HostUserID = hostUserId;
                    gr.HostWords = string.Empty;
                    gr.GuestWords = string.Empty;
                    gr.HostExtraWord = string.Empty;
                    gr.GuestExtraWord = string.Empty;
                    gr.Price = gType.GamePrice;
                    gr.TblGameWord.Add(new TblGameWord()
                    {
                        LetterCount = wrList.Last().Word.Length,
                        WordCount = wq.Item1.Sum(s => s.PlanCount),
                        Words = JsonConvert.SerializeObject(wrList),
                        GamePlanWordCount = JsonConvert.SerializeObject(returnGp),
                        TotalScore = wq.Item1.Sum(s => s.WordLength * s.PlanCount),
                        WordsNotInGame = JsonConvert.SerializeObject(wq.Item2),
                    });
                    _gameRepository.Create(gr);
                    _gameRepository.Save();
                    TakeUserGamePrice(hostUserId, gType.GamePrice);
                    Statics.CurrentGameReqests.Add(gr);
                    //return new CreatedGame() { GameRequestID = gr.ID, Words = wrList, GamePlan = returnGp };
                    return new BoolResponse();

                }
                catch (IndexOutOfRangeException ex)
                {
                    if (failtry < 2)
                    {
                        return CreateGame(hostUserId, gameTypeId, 1);
                    }
                    else
                    {
                        _logger.LogError(ex.Message);
                        return new BoolResponse(false, ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.Message);
                    return new BoolResponse(false, ex.Message);// { IsSuccess = false, Message = ex.Message };
                }
            }
        }

        private vwGameRequest GetUserUnfinishedGame(int userId)
        {
            try
            {
                //delete Games with More than 3 minute waiting for start
                //bargadoondane sekke ha be darkhast konnande ha
                var reqs = _gameRepository.FindByCondition(g => !g.StartDate.HasValue && (DateTime.Now.AddMinutes(-3) > g.RequestDate));
                _gameRepository.DeleteAll(reqs);
                _gameRepository.SaveAsync();
                var gameTypes = _gameRepository.GetGameTypes().ToList();
                foreach (var item in reqs)
                {
                    TakeUserGamePrice(item.HostUserID, -(gameTypes.SingleOrDefault(gt => gt.ID == item.GameType).GamePrice));
                }
                if (_gameRepository.GetVwGameRequest(g => (g.HostUserID == userId || g.GuestUserID == userId) && !g.IsEnd && (!g.LeaverID.HasValue || (g.LeaverID != userId))).Any())
                {
                    vwGameRequest retVal = _gameRepository.GetVwGameRequest(g => (g.HostUserID == userId || g.GuestUserID == userId) && !g.IsEnd && (!g.LeaverID.HasValue || (g.LeaverID != userId))).FirstOrDefault();
                    if (retVal.StartDate.HasValue)
                    {
                        var subtractTotalSec = DateTime.Now.Subtract(retVal.StartDate.Value).TotalSeconds;
                        if (subtractTotalSec > retVal.GameTime)
                        {
                            var gg = _gameRepository.FindByCondition(g => g.ID == retVal.ID).SingleOrDefault();
                            var gType = gameTypes.SingleOrDefault(gt => gt.ID == gg.GameType);
                            if (retVal.GScore > 0 || retVal.HScore > 0)
                            {
                                gg.IsEnd = true;
                                gg.EndDate = DateTime.Now;
                                if (!gg.WinnerUserID.HasValue)//agar karbari az ghabl enseraf nadade bood
                                {
                                    gg.WinnerUserID = (retVal.GScore > retVal.HScore) ? retVal.GuestUserID : (retVal.GScore == retVal.HScore) ? 0 : retVal.HostUserID;
                                    if (gg.WinnerUserID != 0)
                                    {
                                        var loserID = (retVal.GScore > retVal.HScore) ? retVal.HostUserID : retVal.GuestUserID;
                                        var winnerUser = _userService.GetById(gg.WinnerUserID.Value);// ent.TblUsers.SingleOrDefault(u => u.ID == gg.WinnerUserID);
                                        var loserUser = _userService.GetById(loserID.Value);
                                        winnerUser.WinPoint += retVal.GameWinPoint;
                                        winnerUser.Coin += retVal.GameReward;
                                        loserUser.WinPoint -= retVal.GameLosePoint;
                                        _userService.Update(gg.WinnerUserID.Value, winnerUser);
                                        _userService.Update(loserID.Value, loserUser);
                                    }
                                    else
                                    {
                                        var userH = _userService.GetById(gg.HostUserID);
                                        var userG = _userService.GetById(gg.GuestUserID.Value);
                                        userH.WinPoint += retVal.GameDrawPoint;
                                        userH.Coin += retVal.GamePrice;
                                        userG.WinPoint += retVal.GameDrawPoint;
                                        userG.Coin += retVal.GamePrice;
                                        _userService.Update(gg.HostUserID, userH);
                                        _userService.Update(gg.GuestUserID.Value, userG);
                                    }
                                }
                                //for tournoment
                                if (gType.TournomentID.HasValue)
                                {
                                    var tour = _gameRepository.GetKnockoutTournoments().SingleOrDefault(t => t.ID == gType.TournomentID);
                                    var tplanGuest = tour.TblTournomentRound.Where(tr => !tr.IsEnd).OrderBy(t => t.RoundLevel).First().TblTRoundPlan.SingleOrDefault(rp => rp.SeccondUserID == gg.GuestUserID || rp.FirstUserID == gg.GuestUserID);
                                    var tplanHost = tour.TblTournomentRound.Where(tr => !tr.IsEnd).OrderBy(t => t.RoundLevel).First().TblTRoundPlan.SingleOrDefault(rp => rp.SeccondUserID == gg.HostUserID || rp.FirstUserID == gg.HostUserID);
                                    if (tplanGuest != null)
                                    {
                                        if (tplanGuest.FirstUserID == gg.GuestUserID)
                                        {
                                            tplanGuest.FirstUScore += gg.GScore;
                                        }
                                        else
                                        {
                                            tplanGuest.SeccondUScore += gg.GScore;
                                        }
                                    }
                                    if (tplanHost != null)
                                    {
                                        if (tplanHost.FirstUserID == gg.HostUserID)
                                        {
                                            tplanHost.FirstUScore += gg.HScore;
                                        }
                                        else
                                        {
                                            tplanHost.SeccondUScore += gg.HScore;
                                        }
                                    }
                                }
                                _gameRepository.SaveAsync();
                                return new vwGameRequest();
                            }
                            else
                            {
                                _gameRepository.Delete(gg);
                                _gameRepository.SaveAsync();
                                TakeUserGamePrice(gg.HostUserID, -retVal.GamePrice);
                                TakeUserGamePrice(gg.GuestUserID.Value, -retVal.GamePrice);
                                return new vwGameRequest();
                            }
                        }
                    }
                    if (retVal.WinnerUserID.HasValue && retVal.LeaverID == userId)//agar karbari az ghabl enseraf dade bood
                    {
                        return new vwGameRequest();
                    }
                    retVal.GameWords = _gameRepository.FindByCondition(g => (g.HostUserID == userId || g.GuestUserID == userId) && !g.IsEnd && (!g.LeaverID.HasValue || (g.LeaverID != userId))).Include(x => x.TblGameWord).First().TblGameWord.First();
                    return retVal;
                }
                else
                {
                    return new vwGameRequest();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return new vwGameRequest() { ID = -1 };
            }
        }

        private IEnumerable<IEnumerable<T>> GetPermutations<T>(IEnumerable<T> list, int length)
        {
            if (length == 1)
            {
                return list.Select(t => new T[] { t });
            }

            return GetPermutations(list, length - 1)
                .SelectMany(t => list.Where(o => !t.Contains(o)),
                    (t1, t2) => t1.Concat(new T[] { t2 }));
        }

        private List<string> GenerateAWW(TblGameWord gameWords)
        {
            var AllPossibleWords = new List<string>();
            var Words = JsonConvert.DeserializeObject<List<GameWord>>(gameWords.Words);
            var gameRelWord = JsonConvert.DeserializeObject<List<string>>(gameWords.WordsNotInGame);
            var Letters = Words.Last().Word.ToCharArray().ToArray();
            for (int i = 0; i < Letters.Count() - 2; i++)
            {
                foreach (var item in GetPermutations(Letters, Letters.Count() - i))
                {
                    AllPossibleWords.Add(string.Join("", item));
                }
            }
            AllPossibleWords.RemoveAll(w => gameRelWord.Contains(w) || Words.Select(x => x.Word).Contains(w));
            return AllPossibleWords;
        }

        private List<GamePlanWordCount> GetRemainGP(List<GameWord> list1, List<GameWord> list2, List<GamePlanWordCount> list3)
        {
            List<GamePlanWordCount> res = list3.ToList();
            if (list1 != null)
            {
                foreach (var item in list1)
                {
                    res.SingleOrDefault(x => x.LetterCount == item.Word.Length).RemainWordCount++;
                }
            }

            if (list2 != null)
            {
                foreach (var item in list2)
                {
                    res.SingleOrDefault(x => x.LetterCount == item.Word.Length).RemainWordCount++;
                }
            }

            foreach (var item in res)
            {
                item.RemainWordCount = item.WordCount - item.RemainWordCount;
            }
            return res;
        }

        public CreatedGameModel GetUserActiveGame(int userId)
        {
            try
            {
                var UFGame = GetUserUnfinishedGame(userId);
                if (UFGame.ID > 0)
                {
                    List<string> AWW = GenerateAWW(UFGame.GameWords);
                    return new CreatedGameModel()
                    {
                        GameRequestID = UFGame.ID,
                        Letters = JsonConvert.DeserializeObject<List<GameWord>>(UFGame.GameWords.Words).Last().Word.ToCharArray().OrderBy(x => Guid.NewGuid()).ToArray(),
                        GamePlan = GetRemainGP(JsonConvert.DeserializeObject<List<GameWord>>(UFGame.HostWords), JsonConvert.DeserializeObject<List<GameWord>>(UFGame.GuestWords), JsonConvert.DeserializeObject<List<GamePlanWordCount>>(UFGame.GameWords.GamePlanWordCount)),
                        UserScore = (UFGame.HostUserID == userId) ? UFGame.HScore : UFGame.GScore,
                        UserWords = (UFGame.HostUserID == userId) ? JsonConvert.DeserializeObject<List<GameWord>>(UFGame.HostWords) : JsonConvert.DeserializeObject<List<GameWord>>(UFGame.GuestWords),
                        OppWords = (UFGame.HostUserID == userId) ? JsonConvert.DeserializeObject<List<GameWord>>(UFGame.GuestWords) : JsonConvert.DeserializeObject<List<GameWord>>(UFGame.HostWords),
                        IsStart = UFGame.StartDate.HasValue,
                        StartDate = UFGame.StartDate,
                        OppScore = (UFGame.HostUserID == userId) ? UFGame.GScore : UFGame.HScore,
                        OppFullName = (UFGame.HostUserID == userId) ? UFGame.GuestFullName : UFGame.HostFullName,
                        OppUserName = (UFGame.HostUserID == userId) ? UFGame.GuestUserName : UFGame.HostUserName,
                        GameTime = UFGame.GameTime,
                        HelpCount = UFGame.HelpCount,
                        HelpPrice = UFGame.HelpPrice,
                        AllWW = AWW,
                        GameScore = UFGame.GameWords.TotalScore,
                        SecToEnd = UFGame.StartDate.HasValue ? (UFGame.GameTime - DateTime.Now.Subtract(UFGame.StartDate.Value).TotalSeconds) : 0
                    };
                }
                else
                {
                    return new CreatedGameModel();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return new CreatedGameModel();
            }
        }

        public bool CheckGameIsReady(string gameId)
        {
            try
            {
                var game = _gameRepository.FindByCondition(g => g.ID == Convert.ToInt32(gameId)).SingleOrDefault();// ent.TblGameRequests.SingleOrDefault(g => g.ID == Convert.ToInt32(gameId));
                var isBot = _userService.GetById(game.GuestUserID.Value).IsBot;// ent.TblUsers.SingleOrDefault(u => u.ID == game.GuestUserID).IsBot;
                return (isBot || (!game.IsEnd && game.StartDate.HasValue && (game.HScore != 0 || game.GScore != 0)));
            }
            catch (Exception ex)
            {
                _logger.LogGameHub("CheckGameIsReady", ex.Message);
                return false;
            }
        }

        public CancelGameModel CancelGame(int userId, int gameId)
        {
            try
            {
                //using (var ent = DB.Entity)
                //{
                var game = _gameRepository.FindById(gameId);
                if (game != null)
                {
                    var gameType = _gameRepository.GetGameType(game.GameType);
                    var isHost = game.HostUserID == userId;
                    if (game.StartDate.HasValue)
                    {
                        var oppIsBot = _userService.GetById(game.GuestUserID.Value).IsBot;
                        if (oppIsBot && game.HScore == 0 && game.GScore == 0)
                        {
                            TakeUserGamePrice(userId, -gameType.GamePrice);
                            _gameRepository.Delete(game);
                            _gameRepository.Save();
                            return new CancelGameModel() { CancelType = CancelGameType.CancelBeforeStart };
                        }
                        if (game.LeaverID.HasValue && game.LeaverID.Value != userId)
                        {
                            game.IsEnd = true;
                            game.EndDate = DateTime.Now;
                            _gameRepository.Save();
                            return new CancelGameModel() { CancelType = CancelGameType.BothCanceledAndEndGame };
                        }
                        var userScore = (isHost ? game.HScore : game.GScore);
                        var gameWord = _gameRepository.GetGameWord(game.ID);
                        var totalScore = gameWord.TotalScore;
                        if ((totalScore - userScore) < userScore)//bord karbar hatmi shode
                        {
                            game.WinnerUserID = userId;
                            var loserID = (isHost ? game.GuestUserID : game.HostUserID);
                            var winnerUser = _userService.GetById(game.WinnerUserID.Value);
                            var loserUser = _userService.GetById(loserID.Value);
                            winnerUser.WinPoint += gameType.GameWinPoint;
                            winnerUser.Coin += gameType.GameReward;
                            loserUser.WinPoint -= gameType.GameLosePoint;
                            if (oppIsBot)
                            {
                                game.IsEnd = true;
                                game.EndDate = DateTime.Now;
                            }
                            game.LeaverID = userId;
                            _userService.Update(winnerUser.Id, winnerUser);
                            _userService.Update(loserUser.Id, loserUser);
                            _gameRepository.Save();
                            return new CancelGameModel() { CancelType = CancelGameType.WinnerLeft };
                        }
                        else // bord karbar hatmi nashode va karbar bazande bazi mishavad
                        {
                            game.WinnerUserID = (isHost ? game.GuestUserID : game.HostUserID);
                            var loserID = userId;
                            var winnerUser = _userService.GetById(game.WinnerUserID.Value);
                            var loserUser = _userService.GetById(loserID);
                            winnerUser.WinPoint += gameType.GameWinPoint;
                            winnerUser.Coin += gameType.GameReward;
                            loserUser.WinPoint -= gameType.GameLosePoint;
                            if (oppIsBot)
                            {
                                game.IsEnd = true;
                                game.EndDate = DateTime.Now;
                            }
                            game.LeaverID = userId;
                            _userService.Update(winnerUser.Id, winnerUser);
                            _userService.Update(loserUser.Id, loserUser);
                            _gameRepository.Save();
                            return new CancelGameModel() { CancelType = CancelGameType.LooserLeft };
                        }
                    }
                    else
                    {
                        TakeUserGamePrice(userId, -gameType.GamePrice);
                        _gameRepository.Delete(game);
                        _gameRepository.Save();
                        return new CancelGameModel() { CancelType = CancelGameType.CancelBeforeStart };
                    }
                }
                else
                {
                    return new CancelGameModel() { CancelType = CancelGameType.NotCanceled };
                }
                //}
            }
            catch (Exception ex)
            {
                _logger.LogBusinessError("GameServiceCancel", ex.Message);
                return new CancelGameModel() { CancelType = CancelGameType.NotCanceled };
            }
        }

        public GetHelpResultModel GetHelp(int userId, int gameId, bool isRead)
        {
            try
            {
                var game = _gameRepository.FindById(gameId);
                var gType = _gameRepository.GetGameType(game.GameType);
                var isHost = game.HostUserID == userId;
                var user = _userService.GetById(((isHost) ? game.HostUserID : game.GuestUserID.Value));
                var helpCount = (game.HostUserID == userId) ? (!game.HostLetHelpCount.HasValue ? 0 : game.HostLetHelpCount.Value)
                     : (!game.GuestLetHelpCount.HasValue ? 0 : game.GuestLetHelpCount.Value);
                var hostWords = JsonConvert.DeserializeObject<List<GameWord>>(string.IsNullOrEmpty(game.HostWords) ? "" : game.HostWords);
                if (hostWords == null)
                {
                    hostWords = new List<GameWord>();
                }

                var guestWords = JsonConvert.DeserializeObject<List<GameWord>>(string.IsNullOrEmpty(game.GuestWords) ? "" : game.GuestWords);
                if (guestWords == null)
                {
                    guestWords = new List<GameWord>();
                }

                var helpModel = new List<HelpModel>();
                if (isHost)
                {
                    helpModel = string.IsNullOrEmpty(game.HostHelp) ? new List<HelpModel>() : JsonConvert.DeserializeObject<List<HelpModel>>(game.HostHelp);
                }
                else
                {
                    helpModel = string.IsNullOrEmpty(game.GuestHelp) ? new List<HelpModel>() : JsonConvert.DeserializeObject<List<HelpModel>>(game.GuestHelp);
                }
                if (isRead)
                {
                    return new GetHelpResultModel()
                    {
                        IsSuccess = true,
                        HelpCount = helpCount,
                        HelpContent = JsonConvert.SerializeObject(helpModel),
                        UserCoin = user.Coin
                    };
                }
                if (user.Coin < gType.HelpPrice)
                {
                    return new GetHelpResultModel() { IsSuccess = false, Message = "سکه های شما کافی نمی باشد." };
                }

                if (game.IsEnd)
                {
                    return new GetHelpResultModel() { IsSuccess = false, Message = "بازی به اتمام رسیده است." };
                }

                if (helpCount > gType.HelpCount - 1)
                {
                    return new GetHelpResultModel() { IsSuccess = false, Message = "کمک های شما به پایان رسیده است.", HelpCount = gType.HelpCount };
                }
                var gamewords = JsonConvert.DeserializeObject<List<GameWord>>(_gameRepository.GetGameWord(game.ID).Words);
                gamewords.RemoveAll(w => hostWords.Any(c => c.Word == w.Word));
                gamewords.RemoveAll(w => guestWords.Any(c => c.Word == w.Word));
                gamewords = gamewords.OrderBy(gw => Guid.NewGuid()).ToList();
                if (gamewords.Count == 0)
                {
                    return new GetHelpResultModel() { IsSuccess = false, Message = "بازی به اتمام رسیده است." };
                }

                var word = gamewords.First();
                var loopCnt1 = 0;
                while (
                    helpModel.Any(h => h.Word == word.Word && h.LetterIndexes.Count == word.Word.Length) //agar kalame entekhabi ghablan tamame horoofesh be onvane rahnamaee avarde shode bood
                    || helpModel.Any(h => h.WLength == word.Word.Length && h.ID != word.ID && gamewords.Any(x => x.Word == h.Word)) // agar kalame entekhabi tedade horoofesh ba kalame entekhabi ghabli yeki bood va hamoon kalame nabood
                    || loopCnt1 == 20
                    )
                {
                    gamewords = gamewords.OrderBy(gw => Guid.NewGuid()).ToList();
                    word = gamewords.First();
                    loopCnt1++;
                }
                if (loopCnt1 == 10)
                {
                    _logger.LogBusinessError("GetHelp", "HelpLoop --> help model : " + JsonConvert.SerializeObject(helpModel) + "<br />\n\r" + "gameWord : " + JsonConvert.SerializeObject(gamewords));
                    return new GetHelpResultModel() { IsSuccess = false, Message = "خطا.", HelpCount = gType.HelpCount };
                }
                Random rnd = new Random();
                var letIdx = rnd.Next(0, word.Word.Length - 1);
                var loopCnt2 = 0;
                while (helpModel.Any(h => h.Word == word.Word && h.LetterIndexes.Any(ll => ll.Index == letIdx))
                    || loopCnt2 == 20
                    )
                {
                    letIdx = rnd.Next(0, word.Word.Length - 1);
                    loopCnt2++;
                }
                if (loopCnt1 == 10)
                {
                    _logger.LogBusinessError("GetHelp", "HelpLoop1 --> help model : " + JsonConvert.SerializeObject(helpModel) + "<br />\n\r" + "gameWord : " + JsonConvert.SerializeObject(gamewords) + "<br />\n\r word: " + word.Word);
                    return new GetHelpResultModel() { IsSuccess = false, Message = "خطا.", HelpCount = gType.HelpCount };
                }
                if (helpModel.Any(h => h.Word == word.Word))
                {
                    helpModel.SingleOrDefault(h => h.Word == word.Word).LetterIndexes.Add(new LetterIndexModel() { Index = letIdx, Letter = word.Word[letIdx].ToString() });
                }
                else
                {
                    var lidx = new List<LetterIndexModel>();
                    lidx.Add(new LetterIndexModel() { Index = letIdx, Letter = word.Word[letIdx].ToString() });
                    helpModel.Add(new HelpModel()
                    {
                        HelpType = HelpTypeEnum.LetterHelp,
                        Word = word.Word,
                        LetterIndexes = lidx,
                        ID = word.ID,
                        WLength = word.Word.Length
                    });
                }
                helpCount++;
                if (isHost)
                {
                    game.HostLetHelpCount = helpCount;
                    game.HostHelp = JsonConvert.SerializeObject(helpModel);
                }
                else
                {
                    game.GuestLetHelpCount = helpCount;
                    game.GuestHelp = JsonConvert.SerializeObject(helpModel);
                }
                user.Coin = user.Coin - gType.HelpPrice;
                _userService.Update(user.Id, user);
                _gameRepository.SaveAsync();
                //hazf kardane khode kalame az khorooji baraye amniat bishtar komak
                foreach (var item in helpModel)
                {
                    item.Word = "";
                }
                return new GetHelpResultModel()
                {
                    IsSuccess = true,
                    HelpCount = helpCount,
                    HelpContent = JsonConvert.SerializeObject(helpModel),
                    UserCoin = user.Coin
                };

            }
            catch (Exception ex)
            {
                _logger.LogBusinessError("GetHelp", ex.Message);
                return new GetHelpResultModel() { IsSuccess = false, Message = ex.Message };
            }
        }

        public WordGuessResultModel GuessWord(int userId, int gameId, string word)
        {
            try
            {
                using (TransactionScope trans = new TransactionScope(TransactionScopeOption.Required,
                    new TransactionOptions() { IsolationLevel = IsolationLevel.ReadCommitted, Timeout = TimeSpan.FromSeconds(30) }))
                {
                    if (word.Trim() == "" || gameId == 0 || userId == 0)
                    {
                        return new WordGuessResultModel() { IsTrueGuess = false, OppScore = -1, UserScore = -1, IsEnd = false };
                    }
                    //var hostWords = new List<string>();
                    //var guestWords = new List<string>();                    
                    var game = _gameRepository.FindById(gameId);
                    _gameRepository.Reload(game);
                    var gType = _gameRepository.GetGameType(game.GameType);
                    if (game == null)
                    {
                        return new WordGuessResultModel() { IsTrueGuess = false, OppScore = -2, UserScore = -2, IsEnd = true };
                    }
                    var hostWords = JsonConvert.DeserializeObject<List<GameWord>>(string.IsNullOrEmpty(game.HostWords) ? "" : game.HostWords);
                    var guestWords = JsonConvert.DeserializeObject<List<GameWord>>(string.IsNullOrEmpty(game.GuestWords) ? "" : game.GuestWords);
                    var hostExtWords = JsonConvert.DeserializeObject<List<string>>(string.IsNullOrEmpty(game.HostExtraWord) ? "" : game.HostExtraWord);
                    var guestExtWords = JsonConvert.DeserializeObject<List<string>>(string.IsNullOrEmpty(game.GuestExtraWord) ? "" : game.GuestExtraWord);
                    if (hostWords == null)
                    {
                        hostWords = new List<GameWord>();
                    }

                    if (guestWords == null)
                    {
                        guestWords = new List<GameWord>();
                    }
                    if (hostExtWords == null)
                    {
                        hostExtWords = new List<string>();
                    }

                    if (guestExtWords == null)
                    {
                        guestExtWords = new List<string>();
                    }

                    var retGame = new WordGuessResultModel()
                    {
                        IsTrueGuess = false,
                        IsEnd = false,
                        IsExtWord = false,
                        ExtWordCount = 0,
                        UserScore = (game.HostUserID == userId) ? game.HScore : game.GScore,
                        OppScore = (game.GuestUserID == userId) ? game.HScore : game.GScore,
                        OppWords = (game.GuestUserID == userId) ? hostWords : guestWords,
                        UserWords = (game.GuestUserID == userId) ? guestWords : hostWords,
                        SecToEnd = game.StartDate.HasValue ? (gType.GameTime - DateTime.Now.Subtract(game.StartDate.Value).TotalSeconds) : 0
                    };
                    if (game.IsEnd)
                    {
                        retGame.IsEnd = true;
                        trans.Complete();
                        return retGame;
                    }
                    var subtractTotalSec = DateTime.Now.Subtract(game.StartDate.Value).TotalSeconds;
                    if (subtractTotalSec > gType.GameTime)
                    {
                        if (game.WinnerUserID.HasValue)//yeki az sherkat konande ha ghablan enseraf dade ast
                        {
                            game.IsEnd = true;
                            game.EndDate = DateTime.Now;
                            _gameRepository.Save();
                            retGame.IsEnd = true;
                            //for tournoment
                            if (gType.TournomentID.HasValue)
                            {
                                var tour = _gameRepository.GetKnockoutTournoments().SingleOrDefault(t => t.ID == gType.TournomentID);
                                var tplanGuest = tour.TblTournomentRound.Where(tr => !tr.IsEnd).OrderBy(t => t.RoundLevel).First().TblTRoundPlan.SingleOrDefault(rp => rp.SeccondUserID == game.GuestUserID || rp.FirstUserID == game.GuestUserID);
                                var tplanHost = tour.TblTournomentRound.Where(tr => !tr.IsEnd).OrderBy(t => t.RoundLevel).First().TblTRoundPlan.SingleOrDefault(rp => rp.SeccondUserID == game.HostUserID || rp.FirstUserID == game.HostUserID);
                                if (tplanGuest != null)
                                {
                                    if (tplanGuest.FirstUserID == game.GuestUserID)
                                    {
                                        tplanGuest.FirstUScore += game.GScore;
                                    }
                                    else
                                    {
                                        tplanGuest.SeccondUScore += game.GScore;
                                    }
                                }
                                if (tplanHost != null)
                                {
                                    if (tplanHost.FirstUserID == game.HostUserID)
                                    {
                                        tplanHost.FirstUScore += game.HScore;
                                    }
                                    else
                                    {
                                        tplanHost.SeccondUScore += game.HScore;
                                    }
                                }
                            }
                            trans.Complete();
                            return retGame;
                        }
                        if (game.GScore > 0 || game.HScore > 0)
                        {
                            game.IsEnd = true;
                            game.WinnerUserID = (game.GScore > game.HScore) ? game.GuestUserID : (game.GScore == game.HScore) ? 0 : game.HostUserID;
                            game.EndDate = DateTime.Now;
                            var userH = _userService.GetById(game.HostUserID);
                            var userG = _userService.GetById(game.GuestUserID.Value);
                            if (game.WinnerUserID != 0)
                            {
                                var loserID = (game.GScore > game.HScore) ? game.HostUserID : game.GuestUserID;
                                var winnerUser = _userService.GetById(game.WinnerUserID.Value);
                                var loserUser = _userService.GetById(loserID.Value);
                                winnerUser.WinPoint += gType.GameWinPoint;
                                winnerUser.Coin += gType.GameReward;
                                loserUser.WinPoint -= gType.GameLosePoint;
                                _userService.Update(winnerUser.Id, winnerUser);
                                _userService.Update(loserUser.Id, loserUser);
                            }
                            else
                            {
                                userH.WinPoint += gType.GameDrawPoint;
                                userH.Coin += gType.GamePrice;
                                userG.WinPoint += gType.GameDrawPoint;
                                userG.Coin += gType.GamePrice;
                                _userService.Update(userH.Id, userH);
                                _userService.Update(userG.Id, userG);
                            }
                            //for tournoment
                            if (gType.TournomentID.HasValue)
                            {
                                var tour = _gameRepository.GetKnockoutTournoments().SingleOrDefault(t => t.ID == gType.TournomentID);
                                var tplanGuest = tour.TblTournomentRound.Where(tr => !tr.IsEnd).OrderBy(t => t.RoundLevel).First().TblTRoundPlan.SingleOrDefault(rp => rp.SeccondUserID == game.GuestUserID || rp.FirstUserID == game.GuestUserID);
                                var tplanHost = tour.TblTournomentRound.Where(tr => !tr.IsEnd).OrderBy(t => t.RoundLevel).First().TblTRoundPlan.SingleOrDefault(rp => rp.SeccondUserID == game.HostUserID || rp.FirstUserID == game.HostUserID);
                                if (tplanGuest != null)
                                {
                                    if (tplanGuest.FirstUserID == game.GuestUserID)
                                    {
                                        tplanGuest.FirstUScore += game.GScore;
                                    }
                                    else
                                    {
                                        tplanGuest.SeccondUScore += game.GScore;
                                    }
                                }
                                if (tplanHost != null)
                                {
                                    if (tplanHost.FirstUserID == game.HostUserID)
                                    {
                                        tplanHost.FirstUScore += game.HScore;
                                    }
                                    else
                                    {
                                        tplanHost.SeccondUScore += game.HScore;
                                    }
                                }
                            }
                            _gameRepository.Save();
                            retGame.IsEnd = true;
                            trans.Complete();
                            return retGame;
                        }
                        else
                        {
                            _gameRepository.Delete(game);
                            TakeUserGamePrice(game.HostUserID, gType.GamePrice);
                            TakeUserGamePrice(game.GuestUserID.Value, gType.GamePrice);
                            _gameRepository.Save();
                            trans.Complete();
                            return new WordGuessResultModel() { IsTrueGuess = false, OppScore = -2, UserScore = -2, IsEnd = true };
                        }
                    }
                    var gwords = _gameRepository.GetGameWord(game.ID);
                    var gamewords = JsonConvert.DeserializeObject<List<GameWord>>(gwords.Words);
                    var gameRelWord = JsonConvert.DeserializeObject<List<string>>(gwords.WordsNotInGame);
                    var isHost = game.HostUserID == userId;
                    if (!hostWords.Any(w => w.Word == word) && !guestWords.Any(w => w.Word == word) && gamewords.Any(w => w.Word == word))
                    {
                        var b = _gameRepository.FindByCondition(x => x.ID == gameId);
                        retGame.IsTrueGuess = true;
                        if (game.HostUserID == userId)
                        {
                            hostWords.Add(new GameWord()
                            {
                                Word = word,
                                ID = gamewords.SingleOrDefault(w => w.Word == word).ID
                            });
                            if (game.GameType < 7)
                            {
                                game.HScore += word.Length;
                            }
                            else
                            {
                                game.HScore++;
                            }

                            game.HostWords = JsonConvert.SerializeObject(hostWords);
                            retGame.UserScore = game.HScore;
                            retGame.OppScore = game.GScore;
                            retGame.UserWords = hostWords;
                        }
                        else
                        {
                            guestWords.Add(new GameWord()
                            {
                                Word = word,
                                ID = gamewords.SingleOrDefault(w => w.Word == word).ID
                            });
                            if (game.GameType < 7)
                            {
                                game.GScore += word.Length;
                            }
                            else
                            {
                                game.GScore++;
                            }

                            game.GuestWords = JsonConvert.SerializeObject(guestWords);
                            retGame.UserScore = game.GScore;
                            retGame.OppScore = game.HScore;
                            retGame.UserWords = guestWords;
                        }
                        if (hostWords.Count() + guestWords.Count() == gwords.WordCount)
                        {
                            game.IsEnd = true;
                            game.EndDate = DateTime.Now;
                            if (!game.WinnerUserID.HasValue)//agar hich bazikoni az ghabl enseraf nadade bood
                            {
                                game.WinnerUserID = (game.GScore > game.HScore) ? game.GuestUserID : (game.HScore > game.GScore) ? game.HostUserID : 0;
                                if (game.WinnerUserID != 0)
                                {
                                    var loserID = (game.GScore > game.HScore) ? game.HostUserID : game.GuestUserID;
                                    var winnerUser = _userService.GetById(game.WinnerUserID.Value);
                                    var loserUser = _userService.GetById(loserID.Value);
                                    winnerUser.WinPoint += gType.GameWinPoint;
                                    winnerUser.Coin += gType.GameReward;
                                    loserUser.WinPoint -= gType.GameLosePoint;
                                    _userService.Update(winnerUser.Id, winnerUser);
                                    _userService.Update(loserUser.Id, loserUser);
                                }
                                else
                                {
                                    var userH = _userService.GetById(game.HostUserID);
                                    var userG = _userService.GetById(game.GuestUserID.Value);
                                    userH.WinPoint += gType.GameDrawPoint;
                                    userH.Coin += gType.GamePrice;
                                    userG.WinPoint += gType.GameDrawPoint;
                                    userG.Coin += gType.GamePrice;
                                    _userService.Update(userH.Id, userH);
                                    _userService.Update(userG.Id, userG);
                                }
                            }
                            retGame.IsEnd = true;
                            //for tournoment
                            if (gType.TournomentID.HasValue)
                            {
                                var tour = _gameRepository.GetKnockoutTournoments().SingleOrDefault(t => t.ID == gType.TournomentID);
                                var tplanGuest = tour.TblTournomentRound.Where(tr => !tr.IsEnd).OrderBy(t => t.RoundLevel).First().TblTRoundPlan.SingleOrDefault(rp => rp.SeccondUserID == game.GuestUserID || rp.FirstUserID == game.GuestUserID);
                                var tplanHost = tour.TblTournomentRound.Where(tr => !tr.IsEnd).OrderBy(t => t.RoundLevel).First().TblTRoundPlan.SingleOrDefault(rp => rp.SeccondUserID == game.HostUserID || rp.FirstUserID == game.HostUserID);
                                if (tplanGuest != null)
                                {
                                    if (tplanGuest.FirstUserID == game.GuestUserID)
                                    {
                                        tplanGuest.FirstUScore += game.GScore;
                                    }
                                    else
                                    {
                                        tplanGuest.SeccondUScore += game.GScore;
                                    }
                                }
                                if (tplanHost != null)
                                {
                                    if (tplanHost.FirstUserID == game.HostUserID)
                                    {
                                        tplanHost.FirstUScore += game.HScore;
                                    }
                                    else
                                    {
                                        tplanHost.SeccondUScore += game.HScore;
                                    }
                                }
                            }
                        }
                        _gameRepository.Save();
                        trans.Complete();
                        return retGame;
                    }
                    else if (isHost && gameRelWord.Any(r => r == word) && !hostExtWords.Any(w => w == word))
                    {
                        hostExtWords.Add(word);
                        game.HostExtraWord = JsonConvert.SerializeObject(hostExtWords);
                        var userH = _userService.GetById(game.HostUserID);
                        userH.Coin += gType.ExtraWordCoin;
                        _userService.Update(userH.Id, userH);
                        _gameRepository.Save();
                        retGame.IsExtWord = true;
                        retGame.ExtWordCount = hostExtWords.Count;
                        retGame.UserCoin = userH.Coin;
                        trans.Complete();
                        return retGame;
                    }
                    else if (!isHost && gameRelWord.Any(r => r == word) && !guestExtWords.Any(w => w == word))
                    {
                        guestExtWords.Add(word);
                        game.GuestExtraWord = JsonConvert.SerializeObject(guestExtWords);
                        var userG = _userService.GetById(game.GuestUserID.Value);
                        userG.Coin += gType.ExtraWordCoin;
                        _userService.Update(userG.Id, userG);
                        _gameRepository.Save();
                        retGame.IsExtWord = true;
                        retGame.ExtWordCount = guestExtWords.Count;
                        retGame.UserCoin = userG.Coin;
                        trans.Complete();
                        return retGame;
                    }
                    else
                    {
                        return retGame;
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogBusinessError("GuessWord", ex.Message);
                return new WordGuessResultModel() { IsTrueGuess = false, UserScore = -1 };
            }
        }

        public TblGameType GetGameType(int typeId)
        {
            return _gameRepository.GetGameType(typeId);
        }

        public GameForBotModel GetGameForBot(int gameId)
        {
            try
            {
                var game = _gameRepository.GetAll().SingleOrDefault(x => x.ID == gameId);
                var gtype = _gameRepository.GetGameType(game.GameType);
                var gamewords = JsonConvert.DeserializeObject<List<GameWord>>(_gameRepository.GetGameWord(game.ID).Words);
                return new GameForBotModel()
                {
                    Words = gamewords,
                    Letters = gamewords.Last().Word.ToCharArray().Select(s => s.ToString()).ToList()
                    ,
                    GameType = gtype
                };
            }
            catch (Exception ex)
            {
                _logger.LogBot("GetGameForBot", ex.Message);
                return new GameForBotModel();
            }
        }

        public int GetRankListTotalPageCount(decimal pSize)
        {
            var pageCount = Convert.ToInt32(Math.Ceiling(_gameRepository.GetvwUserGameStatistic(u => u.WinPoint > 0).Count() / pSize));
            return pageCount;
        }

        public List<vwUserGameStatistics> GetUserRank(int currentPage = 1, int pageSize = 10)
        {
            var skipCount = (currentPage - 1) * pageSize;
            var res = _gameRepository.GetvwUserGameStatistic(v => v.WinPoint > 0).OrderByDescending(q => q.WinPoint).Skip(skipCount).Take(pageSize).ToList();
            return res;
        }
    }
}

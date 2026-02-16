using LoggerService.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vazhegoon.Business.Interop.Interfaces;
using Vazhegoon.Business.Interop.Models;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.Web.Helpers;

namespace Vazhegoon.Web.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : BaseController<TblGameRequest, CreatedGameModel>
    {
        private readonly IGameService _gameService;        
        private readonly ILoggerManager _logger;
        public GameController(IGameService gameService, ILoggerManager loggerManager = null) : base(gameService, loggerManager)
        {
            _gameService = gameService;
            _logger = loggerManager;
        }

        [HttpGet("createGame")]
        public IActionResult CreateGame([FromQuery]int gameTypeId)
        {
            var result = _gameService.CreateGame(CurrentUserId, gameTypeId);
            return Ok(result);
            }

        [HttpGet("activeGame")]
        public IActionResult GetUserActiveGame()
        {
            var createdGameModel = _gameService.GetUserActiveGame(CurrentUserId);
            OnlineGameModel resultModel = new OnlineGameModel() { HasActiveGame = false };
            if (createdGameModel.GameRequestID > 0)
            {
                resultModel.ActiveGame = createdGameModel;
                resultModel.HasActiveGame = true;
            }

            return Ok(resultModel);
        }

        [HttpGet("cancelGame")]
        public IActionResult CancelGame([FromQuery]int gameId)
        {
            var cancelGameModel = _gameService.CancelGame(CurrentUserId, gameId);
            return Ok(cancelGameModel);
        }

        [HttpGet("getHelp")]
        public IActionResult GetHelp([FromQuery]int gameId, [FromQuery]bool isRead)
        {
            var resultModel = _gameService.GetHelp(CurrentUserId, gameId, isRead);
            return Ok(resultModel);
        }

        [HttpGet("guessWord")]
        public IActionResult GuessWord([FromQuery]int gameId, [FromQuery]string word)
        {
            var resultModel = _gameService.GuessWord(CurrentUserId, gameId, word);
            return Ok(resultModel);
        }

        [HttpGet("userGameStatistic")]
        public IActionResult GetUserGameStatistic()
        {
            var result = _gameService.GetUserGameStatistic(CurrentUserId);
            return Ok(result);
        }

        [HttpGet("userRank")]
        public IActionResult GetUserRank([FromQuery]int currentPage = 1, [FromQuery]int pageSize = 10)
        {
            var result = _gameService.GetUserRank(currentPage, pageSize);
            var totalPages = _gameService.GetRankListTotalPageCount(pageSize);
            return Ok(new
            {
                userRanks = result,
                totalPage = totalPages
            });
        }        

    }
}

using LoggerService.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vazhegoon.Business.Interop.Interfaces;
using Vazhegoon.Business.Interop.Models;
using Vazhegoon.DAL.Interop.Entities;

namespace Vazhegoon.Web.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FreeCoinController : BaseController<TblFreeCoin, FreeCoinModel>
    {
        private IFreeCoinService _freeCoinService;
        private IUserService _userService;
        private readonly ILoggerManager _logger;
        public FreeCoinController(IFreeCoinService freeCoinService, IUserService userService, ILoggerManager loggerManager = null) : base(freeCoinService, loggerManager)
        {
            _freeCoinService = freeCoinService;
            _userService = userService;
            _logger = loggerManager;

        }

        [HttpGet("userFreeCoinChooseCount")]
        public IActionResult GetUserFreeCoinChooseCount()
        {
            var result = _freeCoinService.GetUserFreeCoinChooseCount(CurrentUserId);
            return Ok(result);
        }

        [HttpGet("freeCoinChoices")]
        public IActionResult GetFreeCoinChoices()
        {
            var result = _freeCoinService.GetFreeCoinChoices();
            return Ok(result);
        }

        [HttpGet("freeCoin")]
        public IActionResult GetFreeCoin([FromQuery]int coin)
        {
            var result = _freeCoinService.GetFreeCoin(CurrentUserId, coin);
            return Ok(new
            {
                GetFreeCoinResult = result,
                UserCoin = _userService.getUserCoins(CurrentUserId),
                UserChooseCount = _freeCoinService.GetUserFreeCoinChooseCount(CurrentUserId)
            });
        }
    }
}

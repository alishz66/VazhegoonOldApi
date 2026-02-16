using LoggerService.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Vazhegoon.Business.Interop.Interfaces;
using Vazhegoon.Business.Interop.Models;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.Web.Helpers;
using System;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace Vazhegoon.Web.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : BaseController<TblUser, UserModel>
    {
        private readonly IUserService _userService;
        private readonly ILoggerManager _logger;
        private readonly AppSettings _appSettings;
        public UserController(IOptions<AppSettings> appSettings, IUserService userService, ILoggerManager loggerManager = null) : base(userService, loggerManager)
        {
            _userService = userService;
            _appSettings = appSettings.Value;
            _logger = loggerManager;
        }

        [AllowAnonymous]
        [HttpPost("authenticate")]
        public IActionResult Authenticate([FromBody]UserModel user)
        {
            var result = _userService.Authenticate(user.Username, user.PasswordStr);

            if (!result.Success)
            {
                _logger.LogApiExecutation("User", "Login Faild", user);
                return BadRequest(result.Message);
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_appSettings.Secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim("UserId", result.Entity.Id.ToString()),
                    new Claim("UserName", user.Username.ToString()),
                    new Claim(ClaimTypes.Name, result.Entity.Id.ToString()),
                    new Claim(ClaimTypes.GivenName, user.Username.ToString()),
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            // return basic user info (without password) and token to store client side
            return Ok(new
            {
                User = new
                {
                    Id = result.Entity.Id.ToString(),
                    user.Username,
                    result.Entity.FirstName,
                    result.Entity.LastName,
                    result.Entity.Coin,
                    result.Entity.WinPoint
                },
                Token = tokenString
            });
        }


        [AllowAnonymous]
        [HttpPost("signup")]
        public override async Task<IActionResult> PostAsync([FromBody] UserModel model)
        {
            return await base.PostAsync(model);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetUserProfile()
        {

            var id = CurrentUserId;
            var user = await _userService.GetByIdAsync(id);
            return Ok(new
            {
                Id = user.Id.ToString(),
                user.Username,
                user.FirstName,
                user.LastName,
                user.Coin,
                user.WinPoint
            });
        }

        [HttpGet("userCoins")]
        public IActionResult userCoins()
        {

            var id = CurrentUserId;
            var coins = _userService.getUserCoins(id);
            return Ok(coins);
        }
    }
}

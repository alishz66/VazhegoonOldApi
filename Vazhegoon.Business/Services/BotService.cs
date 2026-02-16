using AutoMapper;
using LoggerService.Interfaces;
using Newtonsoft.Json;
using Vazhegoon.Business.Interop.Models;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.DAL.Interop.Interfaces;
using Vazhegoon.Infra.Communication;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Vazhegoon.Business.Interop.Interfaces;
using System.Linq;

namespace Vazhegoon.Business.Services
{
    public class BotService : BaseService<TblUser, UserModel>, IBotService
    {
        private readonly object lockCreateGame = new object();
        private ILoggerManager _logger;
        private new readonly IMapper _mapper;
        private new readonly IUnitOfWork _unitOfWork;
        private IUserRepository _userRepository;
        private IGameRepository _gameRepository;
        public BotService(IUserRepository userRepository, IMapper mapper, IUnitOfWork unitOfWork, IGameRepository gameRepository, ILoggerManager loggerManager = null)
            : base(userRepository, mapper, unitOfWork)
        {
            if (loggerManager != null)
                _logger = loggerManager;
            _userRepository = userRepository;
            _gameRepository = gameRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public TblUser FindRandomIdleBot()
        {
            try
            {
                //var guests = _userRepository.FindByCondition(x=>x.)
                var bots = _userRepository.FindByCondition(u => u.IsBot && !u.TblGameRequestGuestUser.Any(x => x.GuestUserID == u.ID && !x.IsEnd)).ToList();
                return bots.OrderBy(u => Guid.NewGuid()).First();
                //return _userRepository.FindByCondition(u => u.IsBot && !_gameRepository.FindByCondition(gr => (gr.HostUserID == u.ID || gr.GuestUserID == u.ID) && !gr.IsEnd).Any()).ToList().OrderBy(u => Guid.NewGuid()).First();
            }
            catch (Exception ex)
            {
                _logger.LogBot("FindRandomIdleBot", ex.Message);
                return new TblUser();
            }
        }
    }
}

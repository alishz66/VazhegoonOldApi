using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using AutoMapper;
using LoggerService.Interfaces;
using Newtonsoft.Json;
using Vazhegoon.Business.Interop.Interfaces;
using Vazhegoon.Business.Interop.Models;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.DAL.Interop.Interfaces;
using Vazhegoon.Infra.Communication;

namespace Vazhegoon.Business.Services
{
    public class FreeCoinService : BaseService<TblFreeCoin, FreeCoinModel>, IFreeCoinService
    {
        private ILoggerManager _logger;
        private new readonly IMapper _mapper;
        private new readonly IUnitOfWork _unitOfWork;
        private IFreeCoinRepository _repository;
        private IUserService _userService;
        public FreeCoinService(IFreeCoinRepository repository, IUserService userService, IMapper mapper, IUnitOfWork unitOfWork, ILoggerManager loggerManager = null)
            : base(repository, mapper, unitOfWork)
        {
            if (loggerManager != null)
                _logger = loggerManager;
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _userService = userService;
        }

        public int GetUserFreeCoinChooseCount(int userId)
        {
            var chooseCount = _repository.GetAll().First().ChanceCount;
            var today = DateTime.Today;
            var count = _repository.GetUserFreeCoin(c => c.UserID == userId && c.LastFreeCoinDate > today).Count();
            var res = chooseCount - count;
            return (res <= 0) ? 0 : res;
        }

        public List<int> GetFreeCoinChoices()
        {
            List<int> choices = JsonConvert.DeserializeObject<List<int>>(_repository.GetAll().First().Choices);
            return choices.OrderBy(c => Guid.NewGuid()).ToList();
        }

        public BoolResponse GetFreeCoin(int userId, int coin)
        {
            var userChooseCount = GetUserFreeCoinChooseCount(userId);
            if (GetFreeCoinChoices().Contains(coin) && (userChooseCount > 0))
            {
                var user = _userService.GetById(userId);//.Coin += coin;
                user.Coin += coin;
                _userService.Update(userId, user);
                _repository.CreateUserFreeCoin(new TblUserFreeCoin() { LastFreeCoinDate = DateTime.Now, UserID = userId });
                _repository.Save();
                return new BoolResponse(true, "");
            }
            if (userChooseCount == 0)
            {
                return new BoolResponse(false, "تعداد انتخاب های شما به پایان رسیده");
            }
            else
                return new BoolResponse(false, "آیتم انتخابی صحیح نمی باشد.");
        }
    }
}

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
using System.Security.Cryptography;

namespace Vazhegoon.Business.Services
{
    public class UserService : BaseService<TblUser, UserModel>, IUserService
    {
        private readonly object lockCreateGame = new object();
        private ILoggerManager _logger;
        private new readonly IMapper _mapper;
        private new readonly IUnitOfWork _unitOfWork;
        private IUserRepository _userRepository;
        public UserService(IUserRepository userRepository, IMapper mapper, IUnitOfWork unitOfWork, ILoggerManager loggerManager = null)
            : base(userRepository, mapper, unitOfWork)
        {
            if (loggerManager != null)
                _logger = loggerManager;
            _userRepository = userRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public override async Task<CRUDResponse<UserModel>> SaveAsync(UserModel saveModel)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(saveModel.PasswordStr))
                    return new CRUDResponse<UserModel>("پسورد نمی تواند خالی باشد.");

                if (_userRepository.AnyUserName(saveModel.Username))
                    return new CRUDResponse<UserModel>($"نام کاربری ${saveModel.Username} قبلا انتخاب شده است.");

                byte[] passwordHash, passwordSalt;
                CreatePasswordHash(saveModel.PasswordStr, out passwordHash, out passwordSalt);
                var model = _mapper.Map<UserModel, TblUser>(saveModel);
                model.PasswordHash = passwordHash;
                model.PasswordSalt = passwordSalt;
                model.Password = "";
                await _baseRepository.CreateAsync(model);
                await _unitOfWork.CompleteAsync();

                var retModel = _mapper.Map<TblUser, UserModel>(model);

                return new CRUDResponse<UserModel>(retModel);
            }
            catch (Exception ex)
            {
                _logger.LogBusinessError("User", $"خطا در ذخیره سازی کاربر : ${ex}", JsonConvert.SerializeObject(saveModel));
                return new CRUDResponse<UserModel>("خطا در ذخیره سازی کاربر : " + ex.Message);
            }
        }
        public string EncodeMD5(string value)
        {
            var a = MD5CryptoServiceProvider.Create();
            return Encoding.UTF8.GetString(a.ComputeHash(Encoding.UTF8.GetBytes(value)));
        }
        public CRUDResponse<UserModel> Authenticate(string username, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                    return new CRUDResponse<UserModel>("نام کاربری یا رمز عبور صحیح نمی باشد");

                var user = _userRepository.FindByUserName(username);

                // check if username exists
                if (user == null)
                    return new CRUDResponse<UserModel>("نام کاربری یا رمز عبور صحیح نمی باشد");

                //taviz password baraye karbarani ke password ghadimi darand
                #region change old password
                if (!string.IsNullOrEmpty(user.Password))
                {
                    if (user.Password == EncodeMD5(password))//password is correct
                    {
                        byte[] passwordHash, passwordSalt;
                        CreatePasswordHash(password, out passwordHash, out passwordSalt);
                        user.PasswordHash = passwordHash;
                        user.PasswordSalt = passwordSalt;
                        user.Password = "";
                        //_baseRepository.Update(user);
                        //_unitOfWork.Complete();
                    }
                    else
                    {
                        user.LastFaildTryDate = DateTime.Now;
                        user.FaildTryCount = user.FaildTryCount + 1;
                        _baseRepository.Update(user);
                        _unitOfWork.Complete();
                        return new CRUDResponse<UserModel>("نام کاربری یا رمز عبور صحیح نمی باشد");
                    }
                }
                #endregion
                if (!VerifyPasswordHash(password, user.PasswordHash, user.PasswordSalt))// check if password is correct
                {
                    user.LastFaildTryDate = DateTime.Now;
                    user.FaildTryCount = user.FaildTryCount + 1;
                    _baseRepository.Update(user);
                    _unitOfWork.Complete();
                    return new CRUDResponse<UserModel>("نام کاربری یا رمز عبور صحیح نمی باشد");
                }


                user.LastLoginDate = DateTime.Now;
                _baseRepository.Update(user);
                _unitOfWork.Complete();
                // authentication successful
                var retModel = _mapper.Map<TblUser, UserModel>(user);

                return new CRUDResponse<UserModel>(retModel);
            }
            catch (Exception ex)
            {
                _logger.LogBusinessError("User", $"خطا در ورود کاربر : ${ex}");
                return new CRUDResponse<UserModel>("خطا در ورود کاربر");
            }
        }

        public int getUserCoins(int userId)
        {
            try
            {
                return _userRepository.FindById(userId).Coin;
            }
            catch (Exception ex)
            {
                _logger.LogBusinessError("User", "خطا در خواندن سکه های کاربر : " + ex.Message);
                return 0;
            }
        }

        public override CRUDResponse<UserModel> Update(int id, UserModel updatedModel)
        {
            try
            {
                var existingModel = _userRepository.FindById(id);

                if (existingModel == null)
                    return new CRUDResponse<UserModel>("User not found.");
                _mapper.Map(updatedModel, existingModel);
                if (!string.IsNullOrWhiteSpace(updatedModel.PasswordStr))
                {
                    byte[] passwordHash, passwordSalt;
                    CreatePasswordHash(updatedModel.PasswordStr, out passwordHash, out passwordSalt);

                    existingModel.PasswordHash = passwordHash;
                    existingModel.PasswordSalt = passwordSalt;
                }
                _userRepository.Update(existingModel);
                _unitOfWork.Complete();
                var retModel = _mapper.Map<TblUser, UserModel>(existingModel);
                return new CRUDResponse<UserModel>(retModel);
            }
            catch (Exception ex)
            {
                _logger.LogBusinessError("User", $"خطا در ویرایش کاربر : ${ex}", JsonConvert.SerializeObject(updatedModel));
                return new CRUDResponse<UserModel>("خطا در ویرایش کاربر : " + ex.Message);
            }
        }

        public override async Task<CRUDResponse<UserModel>> UpdateAsync(int id, UserModel updatedModel)
        {
            try
            {
                var existingModel = await _userRepository.FindByIdAsync(id);

                if (existingModel == null)
                    return new CRUDResponse<UserModel>("User not found.");
                _mapper.Map(updatedModel, existingModel);
                if (!string.IsNullOrWhiteSpace(updatedModel.PasswordStr))
                {
                    byte[] passwordHash, passwordSalt;
                    CreatePasswordHash(updatedModel.PasswordStr, out passwordHash, out passwordSalt);

                    existingModel.PasswordHash = passwordHash;
                    existingModel.PasswordSalt = passwordSalt;
                }
                _userRepository.Update(existingModel);
                await _unitOfWork.CompleteAsync();
                var retModel = _mapper.Map<TblUser, UserModel>(existingModel);
                return new CRUDResponse<UserModel>(retModel);
            }
            catch (Exception ex)
            {
                _logger.LogBusinessError("User", $"خطا در ویرایش کاربر : ${ex}", JsonConvert.SerializeObject(updatedModel));
                return new CRUDResponse<UserModel>("خطا در ویرایش کاربر : " + ex.Message);
            }
        }

        #region Private Methods
        private static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            if (password == null) throw new ArgumentNullException("password");
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Value cannot be empty or whitespace only string.", "password");

            using (var hmac = new System.Security.Cryptography.HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            }
        }

        private static bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
        {
            if (password == null) throw new ArgumentNullException("password");
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Value cannot be empty or whitespace only string.", "password");
            if (storedHash.Length != 64) throw new ArgumentException("Invalid length of password hash (64 bytes expected).", "passwordHash");
            if (storedSalt.Length != 128) throw new ArgumentException("Invalid length of password salt (128 bytes expected).", "passwordHash");

            using (var hmac = new System.Security.Cryptography.HMACSHA512(storedSalt))
            {
                var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                for (int i = 0; i < computedHash.Length; i++)
                {
                    if (computedHash[i] != storedHash[i]) return false;
                }
            }

            return true;
        }

        #endregion

        public int GetBotDifficulty(int botId)
        {
            try
            {
                return _userRepository.FindById(botId).DifficultyLevel.Value;
            }
            catch (Exception)
            {
                return 70;
            }
        }

    }
}

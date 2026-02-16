using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Vazhegoon.Business.Interop.Interfaces;
using Vazhegoon.DAL.Interop.Interfaces;
using Vazhegoon.Infra.Communication;
using Vazhegoon.Infra.Extensions;
using Vazhegoon.Infra.Models.Fetching;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Vazhegoon.Business.Services
{
    public abstract class BaseService<TEntity, TModel> : IBaseService<TEntity, TModel>
        where TEntity : class
        where TModel : class
    {

        protected IBaseRepository<TEntity> _baseRepository;
        protected readonly IMapper _mapper;
        protected readonly IUnitOfWork _unitOfWork;
        public BaseService(IBaseRepository<TEntity> baseRepository, IMapper mapper, IUnitOfWork unitOfWork)
        {
            this._baseRepository = baseRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public virtual async Task<CRUDResponse<TModel>> DeleteAsync(int id)
        {
            var existingModel = await _baseRepository.FindByIdAsync(id);

            if (existingModel == null)
                return new CRUDResponse<TModel>(typeof(TEntity).Name + " not found.");

            try
            {
                _baseRepository.Delete(existingModel);
                await _unitOfWork.CompleteAsync();
                var retModel = _mapper.Map<TEntity, TModel>(existingModel);
                return new CRUDResponse<TModel>(retModel);
            }
            catch (Exception ex)
            {
                // Do some logging
                return new CRUDResponse<TModel>("An error occurred when deleting the " + typeof(TEntity).Name + ":" + ex.Message);
            }
        }

        public virtual async Task<IEnumerable<TModel>> ListAsync()
        {
            var list = await _baseRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<TEntity>, IEnumerable<TModel>>(list);
        }
        public virtual async Task<FetchingResult> ListAsync(FetchingModel fetchingModel)
        {
            var list = _baseRepository.GetAll();
            var result = await list.BindFetchingInfo(fetchingModel, _mapper.Map<IEnumerable<TEntity>, IEnumerable<TModel>>);
            return result;
        }

        public async Task<IEnumerable<TModel>> ListWithIncludeAsync(params string[] fields)
        {
            try
            {
                var list = await _baseRepository.GetAllWithIncludeAsync(fields);
                return _mapper.Map<IEnumerable<TEntity>, IEnumerable<TModel>>(list);
            }
            catch (Exception err)
            {
                throw err;
            }
        }
        public async Task<FetchingResult> ListWithIncludeAsync(FetchingModel fetchingModel, params string[] fields)
        {
            var list = _baseRepository.GetAll();
            foreach (var item in fields)
            {
                list = list.Include(item);
            }
            var result = await list.BindFetchingInfo(fetchingModel, _mapper.Map<IEnumerable<TEntity>, IEnumerable<TModel>>);
            return result;
        }
        public virtual async Task<CRUDResponse<TModel>> SaveAsync(TModel saveModel)
        {
            try
            {
                var model = _mapper.Map<TModel, TEntity>(saveModel);
                await _baseRepository.CreateAsync(model);
                await _unitOfWork.CompleteAsync();

                var retModel = _mapper.Map<TEntity, TModel>(model);

                return new CRUDResponse<TModel>(retModel);
            }
            catch (Exception ex)
            {
                // Do some logging stuff
                return new CRUDResponse<TModel>("An error occurred when saving the " + typeof(TEntity).Name + ": " + ex.Message);
            }
        }

        public virtual async Task<CRUDResponse<TModel>> UpdateAsync(int id, TModel updatedModel)
        {
            var existingModel = await _baseRepository.FindByIdAsync(id);

            if (existingModel == null)
                return new CRUDResponse<TModel>(typeof(TEntity).Name + " not found.");
            _mapper.Map(updatedModel, existingModel);

            try
            {
                _baseRepository.Update(existingModel);
                await _unitOfWork.CompleteAsync();
                var retGModel = _mapper.Map<TEntity, TModel>(existingModel);
                return new CRUDResponse<TModel>(retGModel);
            }
            catch (Exception ex)
            {
                // Do some logging stuff
                return new CRUDResponse<TModel>($"An error occurred when updating the " + typeof(TEntity).Name + " : " + ex.Message);
            }
        }

        public virtual CRUDResponse<TModel> Update(int id, TModel updatedModel)
        {
            var existingModel = _baseRepository.FindById(id);

            if (existingModel == null)
                return new CRUDResponse<TModel>(typeof(TEntity).Name + " not found.");
            _mapper.Map(updatedModel, existingModel);

            try
            {
                _baseRepository.Update(existingModel);
                _unitOfWork.Complete();
                var retGModel = _mapper.Map<TEntity, TModel>(existingModel);
                return new CRUDResponse<TModel>(retGModel);
            }
            catch (Exception ex)
            {
                // Do some logging stuff
                return new CRUDResponse<TModel>($"An error occurred when updating the " + typeof(TEntity).Name + " : " + ex.Message);
            }
        }

        public virtual async Task<TModel> GetByIdAsync(int id)
        {
            var model = await _baseRepository.FindByIdAsync(id);
            var retModel = _mapper.Map<TEntity, TModel>(model);
            return retModel;
        }
        public virtual TModel GetById(int id)
        {
            var model = _baseRepository.FindById(id);
            var retModel = _mapper.Map<TEntity, TModel>(model);
            return retModel;
        }

        public IEnumerable<TModel> List()
        {
            var list = _baseRepository.GetAll();
            return _mapper.Map<IEnumerable<TEntity>, IEnumerable<TModel>>(list);
        }
    }
}

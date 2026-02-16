using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Vazhegoon.Infra.Communication;
using Vazhegoon.Infra.Models.Fetching;

namespace Vazhegoon.Business.Interop.Interfaces
{
    public interface IBaseService<TEntity, TModel> where TEntity : class where TModel : class
    {
        Task<IEnumerable<TModel>> ListAsync();
        IEnumerable<TModel> List();
        Task<FetchingResult> ListAsync(FetchingModel fetchingModel);
        Task<TModel> GetByIdAsync(int id);
        TModel GetById(int id);
        Task<IEnumerable<TModel>> ListWithIncludeAsync(params string[] fields);
        Task<FetchingResult> ListWithIncludeAsync(FetchingModel fetchingModel, params string[] fields);
        Task<CRUDResponse<TModel>> SaveAsync(TModel saveModel);
        Task<CRUDResponse<TModel>> UpdateAsync(int id, TModel updateModel);
        CRUDResponse<TModel> Update(int id, TModel updatedModel);
        Task<CRUDResponse<TModel>> DeleteAsync(int id);
    }
}

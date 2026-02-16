using LoggerService.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Vazhegoon.Business.Interop.Interfaces;
using Vazhegoon.Infra.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Vazhegoon.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController<TEntity, TModel> : ControllerBase where TModel : class where TEntity : class
    {
        public int CurrentUserId
        {
            get
            {
                try
                {
                    var uid = int.Parse(User.FindFirst("UserId").Value);
                    return uid;
                }
                catch
                {
                    return 0;
                }
            }
        }
        private ILoggerManager _logger;
        public readonly IBaseService<TEntity, TModel> _baseService;
        public BaseController(IBaseService<TEntity, TModel> baseService, ILoggerManager loggerManager = null)
        {
            _baseService = baseService;
            if (loggerManager != null)
                _logger = loggerManager;
        }

        [HttpGet]
        public virtual async Task<IEnumerable<TModel>> GetAllAsync()
        {
            _logger.LogApiExecutation(typeof(TEntity).Name, "fetch all");
            var list = await _baseService.ListAsync();
            _logger.LogApiExecutation(typeof(TEntity).Name, $"Returning {list.Count()} items");
            return list;
        }

        [HttpPost]
        public virtual async Task<IActionResult> PostAsync([FromBody] TModel model)
        {
            _logger.LogApiExecutation(typeof(TEntity).Name, "InsertStart ", JsonConvert.SerializeObject(model));
            if (!ModelState.IsValid)
            {
                _logger.LogApiExecutation(typeof(TEntity).Name, "model not valid for Insert");
                return BadRequest(ModelState.GetErrorMessages());
            }
            var result = await _baseService.SaveAsync(model);
            if (!result.Success)
                return BadRequest(result.Message);
            _logger.LogApiExecutation(typeof(TEntity).Name, "InsertEndSuccess");

            return Ok(result.Entity);
        }
        [HttpPut("{id}")]
        public virtual async Task<IActionResult> PutAsync(int id, [FromBody] TModel model)
        {
            _logger.LogApiExecutation(typeof(TEntity).Name, "EditStart", JsonConvert.SerializeObject(model));
            if (!ModelState.IsValid)
            {
                _logger.LogApiExecutation(typeof(TEntity).Name, "model not valid for Edit");
                return BadRequest(ModelState.GetErrorMessages());
            }

            //var category = _mapper.Map<SaveCategoryResource, Category>(resource);
            var result = await _baseService.UpdateAsync(id, model);
            if (!result.Success)
                return BadRequest(result.Message);
            _logger.LogApiExecutation(typeof(TEntity).Name, "EditEndSuccess ");

            //var categoryResource = _mapper.Map<Category, CategoryResource>(result.Category);
            return Ok(result.Entity);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            _logger.LogApiExecutation(typeof(TEntity).Name, "DeleteStart", $"id : {id.ToString()}");
            var result = await _baseService.DeleteAsync(id);

            if (!result.Success)
                return BadRequest(result.Message);

            _logger.LogApiExecutation(typeof(TEntity).Name, "DeleteEndSuccess");

            return Ok(result.Entity);
        }
    }
}

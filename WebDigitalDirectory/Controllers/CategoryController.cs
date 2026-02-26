using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebDigitalDirectory.Data.Entities;
using WebDigitalDirectory.Interfaces;

namespace WebDigitalDirectory.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private ILogger _logger;
        private ICategoryManager _categoryManager;
        public CategoryController(ILogger<ServicesController> logger, ICategoryManager categoryManager)
        {
            _logger = logger;
            _categoryManager = categoryManager;
        }

        [HttpPost("add-new-category")]
        public ActionResult<CategoryMaster> AddNewService(CategoryMaster categoryObj)
        {
            try
            {
                _categoryManager.AddCategory(categoryObj);
                return categoryObj;
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, ex.Message);
                throw;
            }
        }
    }
}

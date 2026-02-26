using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDigitalDirectory.Data;

namespace WebDigitalDirectory.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class APIDataController : ControllerBase
    {
        private readonly DigitalDirectoryDbContext _dbContext;

        public APIDataController(DigitalDirectoryDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            var cakes = await _dbContext.Cake.ToListAsync();
            return Ok(cakes);
        }
    }
}

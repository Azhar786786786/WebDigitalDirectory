using Microsoft.EntityFrameworkCore;
using WebDigitalDirectory.Data;
using WebDigitalDirectory.Data.Entities;
using WebDigitalDirectory.Interfaces;

namespace WebDigitalDirectory.Services
{
    public class CategoryService : ICategoryManager
    {
        private readonly DigitalDirectoryDbContext _dbContext;

        public CategoryService(DigitalDirectoryDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public CategoryMaster AddCategory(CategoryMaster category)
        {
            _dbContext.CategoryMaster.Add(category);  // pass the table object 
            _dbContext.SaveChanges();
            return category;
        }
    }
}

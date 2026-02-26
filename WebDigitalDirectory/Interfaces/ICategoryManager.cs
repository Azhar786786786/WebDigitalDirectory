using WebDigitalDirectory.Data.Entities;

namespace WebDigitalDirectory.Interfaces
{
    /// <summary>
    /// manager for category
    /// </summary>
    public interface ICategoryManager
    {
        public CategoryMaster AddCategory(CategoryMaster category);
    }
}

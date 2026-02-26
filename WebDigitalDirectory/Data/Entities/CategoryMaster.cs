namespace WebDigitalDirectory.Data.Entities
{
    public class CategoryMaster
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}

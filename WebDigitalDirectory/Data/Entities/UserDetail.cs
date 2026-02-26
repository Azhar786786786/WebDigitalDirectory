namespace WebDigitalDirectory.Data.Entities
{
    public class UserDetail
    {
        public string Email { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;

        public static implicit operator Task(UserDetail v)
        {
            throw new NotImplementedException();
        }
    }
}

using WebDigitalDirectory.Data.Entities;

namespace WebDigitalDirectory.Data.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public bool IsAuthSuccessful { get; set; }

        public UserMaster UserMasterDetails { get; set; }
    }
}

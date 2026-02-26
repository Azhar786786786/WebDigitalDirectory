using Google.Apis.Auth;
using WebDigitalDirectory.Data.DTOs;

namespace WebDigitalDirectory.Interfaces
{
    public interface IJwtHandler
    {
        public Task<GoogleJsonWebSignature.Payload> VerifyGoogleToken(ExternalAuthDto externalAuth);
    }
}

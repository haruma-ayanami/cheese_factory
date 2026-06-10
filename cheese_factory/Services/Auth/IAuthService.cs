using cheese_factory.DTOs;

namespace cheese_factory.Services.Auth;

public interface IAuthService
{
    Task<LoginResultDto> LoginAsync(string login, string password);
}

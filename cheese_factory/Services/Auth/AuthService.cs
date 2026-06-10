using cheese_factory.Data;
using cheese_factory.DTOs;
using Microsoft.EntityFrameworkCore;

namespace cheese_factory.Services.Auth;

public class AuthService : IAuthService
{
    private readonly IDbContextFactory<CheeseFactoryDbContext> _contextFactory;
    private readonly IPasswordService _passwordService;

    public AuthService(IDbContextFactory<CheeseFactoryDbContext> contextFactory, IPasswordService passwordService)
    {
        _contextFactory = contextFactory;
        _passwordService = passwordService;
    }

    public async Task<LoginResultDto> LoginAsync(string login, string password)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var user = await context.Users
            .Include(u => u.Employee)
            .ThenInclude(e => e!.Person)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Login == login && u.ActivityFlag == "Активен");

        if (user is null)
        {
            return LoginResultDto.Failed("Пользователь не найден или отключен.");
        }

        if (!_passwordService.VerifyPassword(password, user.PasswordHash))
        {
            return LoginResultDto.Failed("Неверный пароль.");
        }

        return LoginResultDto.Success(user.Id, user.Login, user.SystemRole);
    }
}

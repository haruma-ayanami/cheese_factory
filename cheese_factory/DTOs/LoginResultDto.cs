namespace cheese_factory.DTOs;

public class LoginResultDto
{
    public bool IsSuccess { get; init; }
    public string? ErrorMessage { get; init; }
    public int? UserId { get; init; }
    public string? Login { get; init; }
    public string? Role { get; init; }

    public static LoginResultDto Success(int userId, string login, string role)
    {
        return new LoginResultDto
        {
            IsSuccess = true,
            UserId = userId,
            Login = login,
            Role = role
        };
    }

    public static LoginResultDto Failed(string errorMessage)
    {
        return new LoginResultDto
        {
            IsSuccess = false,
            ErrorMessage = errorMessage
        };
    }
}

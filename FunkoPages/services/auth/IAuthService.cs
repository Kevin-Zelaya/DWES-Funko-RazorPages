
using Microsoft.AspNetCore.Identity;

public interface IAuthService
{
    Task<IdentityResult> RegisterAsync(
        string username,
        string email,
        string password);

    Task<SignInResult> LoginAsync(
        string email,
        string password,
        bool rememberMe);

    Task LogoutAsync();
}

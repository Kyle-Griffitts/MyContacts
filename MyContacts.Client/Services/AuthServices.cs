using MyContacts.SharedLibrary.Models;
using Microsoft.AspNetCore.Components;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using MyContacts.Client.Auth;

namespace MyContacts.Client.Services
{
    public interface IAuthService
    {
        Task<(bool Success, string? Error)> LoginAsync(LoginModel credentials);
        Task LogoutAsync();
    }

    public class AuthService : IAuthService
    {
        private readonly HttpClient _http;
        private readonly TokenAuthenticationStateProvider _authProvider;

        public AuthService(HttpClient http, TokenAuthenticationStateProvider authProvider)
        {
            _http = http;
            _authProvider = authProvider;
        }

        public async Task<(bool Success, string? Error)> LoginAsync(LoginModel credentials)
        {
            // Post credentials to API (adjust URL)
            var response = await _http.PostAsJsonAsync("api/auth/login", credentials);

            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content.ReadAsStringAsync();
                return (false, string.IsNullOrWhiteSpace(message) ? "Login failed." : message);
            }

            var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
            var token = auth?.AccessToken;

            if (string.IsNullOrWhiteSpace(token))
                return (false, "No access token returned from server.");

            await _authProvider.MarkUserAsAuthenticated(token);
            return (true, null);
        }

        public Task LogoutAsync()
        {
            return _authProvider.MarkUserAsLoggedOut();
        }
    }
}
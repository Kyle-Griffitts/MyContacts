using Microsoft.JSInterop;
using System.Threading.Tasks;

namespace MyContacts.Client.Services
{
    public class TokenStorage : ITokenStorage
    {
        private const string TokenKey = "mycontacts_access_token";
        private readonly IJSRuntime _js;

        public TokenStorage(IJSRuntime js) => _js = js;

        public async Task SetTokenAsync(string token)
        {
            await _js.InvokeVoidAsync("localStorage.setItem", TokenKey, token);
        }

        public async Task<string?> GetTokenAsync()
        {
            return await _js.InvokeAsync<string?>("localStorage.getItem", TokenKey);
        }

        public async Task RemoveTokenAsync()
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        }
    }
}

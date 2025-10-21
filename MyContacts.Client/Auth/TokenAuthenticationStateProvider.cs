using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace MyContacts.Client.Auth
{
    public class TokenAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly Services.ITokenStorage _tokenStorage;

        public TokenAuthenticationStateProvider(Services.ITokenStorage tokenStorage)
        {
            _tokenStorage = tokenStorage;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var token = await _tokenStorage.GetTokenAsync();
            if (string.IsNullOrWhiteSpace(token))
            {
                var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
                return new AuthenticationState(anonymous);
            }

            var principal = CreateClaimsPrincipalFromJwt(token);
            return new AuthenticationState(principal);
        }

        public async Task MarkUserAsAuthenticated(string token)
        {
            await _tokenStorage.SetTokenAsync(token);
            var principal = CreateClaimsPrincipalFromJwt(token);
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(principal)));
        }

        public async Task MarkUserAsLoggedOut()
        {
            await _tokenStorage.RemoveTokenAsync();
            var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(anonymous)));
        }

        private ClaimsPrincipal CreateClaimsPrincipalFromJwt(string jwt)
        {
            var handler = new JwtSecurityTokenHandler();

            try
            {
                var token = handler.ReadJwtToken(jwt);
                var identity = new ClaimsIdentity(GetClaimsFromJwt(token), "jwt");
                return new ClaimsPrincipal(identity);
            }
            catch
            {
                return new ClaimsPrincipal(new ClaimsIdentity());
            }
        }

        private IEnumerable<Claim> GetClaimsFromJwt(JwtSecurityToken token)
        {
            foreach (var claim in token.Claims)
            {
                yield return new Claim(claim.Type, claim.Value);
            }
        }
    }
}
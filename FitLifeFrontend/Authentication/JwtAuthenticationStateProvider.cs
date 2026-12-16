using System.Security.Claims;
using FitLifeFrontend.Models;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace FitLifeFrontend.Authentication;

public class JwtAuthenticationStateProvider
    : AuthenticationStateProvider
{
    private readonly IJSRuntime _js;

    public JwtAuthenticationStateProvider(IJSRuntime js)
    {
        _js = js;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var session = await _js.InvokeAsync<AuthSession?>(
                "fitlifeAuth.getSession");

            if (session == null || string.IsNullOrWhiteSpace(session.Token))
                return AnonymousState();

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, session.FullName),
                new("MedlemId", session.MedlemId)
            };

            var identity = new ClaimsIdentity(
                claims,
                authenticationType: "FitLifeJwt");

            return new AuthenticationState(
                new ClaimsPrincipal(identity));
        }
        catch (JSException)
        {
            return AnonymousState();
        }
    }

    public void NotifyUserAuthentication()
    {
        NotifyAuthenticationStateChanged(
            GetAuthenticationStateAsync());
    }

    public void NotifyUserLogout()
    {
        NotifyAuthenticationStateChanged(
            Task.FromResult(AnonymousState()));
    }

    private static AuthenticationState AnonymousState()
    {
        return new AuthenticationState(
            new ClaimsPrincipal(new ClaimsIdentity()));
    }
}
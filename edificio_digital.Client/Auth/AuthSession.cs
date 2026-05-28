using AppConstants = edificio_digital.Client.Common.ClientAppConstants;
using Core = edificio_digital.Models.Common.AppConstants;
using Microsoft.AspNetCore.Components;

namespace edificio_digital.Client.Auth;

/// <summary>
/// Cierra sesión en cliente y servidor: limpia access token, revoca refresh (cookie) y redirige a login.
/// </summary>
public class AuthSession(
    HttpClient http,
    TokenStorage tokenStorage,
    JwtAuthenticationStateProvider authState,
    NavigationManager nav)
{
    public async Task SignOutAsync()
    {
        await tokenStorage.RemoveAccessTokenAsync();
        authState.NotifySignedOut();

        try
        {
            await http.PostAsync(Core.ApiRoutes.Auth.Logout, null);
        }
        catch
        {
            // La cookie puede seguir activa si falla la red; el access token ya no existe en el cliente.
        }

        nav.NavigateTo(AppConstants.BlazorRoutes.Login, forceLoad: true);
    }
}

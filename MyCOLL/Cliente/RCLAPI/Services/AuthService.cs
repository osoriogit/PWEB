using System.Net.Http.Json;
using Blazored.LocalStorage;
using Shared.DTOs;

namespace RCLAPI.Services;

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;
    private const string TokenKey = "authToken";
    private const string UserKey = "currentUser";

    public AuthService(HttpClient httpClient, ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }

    public async Task<AuthResponseDTO> LoginAsync(LoginDTO loginDto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", loginDto);
            var result = await response.Content.ReadFromJsonAsync<AuthResponseDTO>();

            if (result?.Success == true && !string.IsNullOrEmpty(result.Token))
            {
                await _localStorage.SetItemAsStringAsync(TokenKey, result.Token);
                if (result.User != null)
                {
                    await _localStorage.SetItemAsync(UserKey, result.User);
                }
            }

            return result ?? new AuthResponseDTO { Success = false, Message = "Erro ao processar resposta" };
        }
        catch (Exception ex)
        {
            return new AuthResponseDTO { Success = false, Message = ex.Message };
        }
    }

    public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO registerDto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", registerDto);
            var result = await response.Content.ReadFromJsonAsync<AuthResponseDTO>();
            return result ?? new AuthResponseDTO { Success = false, Message = "Erro ao processar resposta" };
        }
        catch (Exception ex)
        {
            return new AuthResponseDTO { Success = false, Message = ex.Message };
        }
    }

    public async Task LogoutAsync()
    {
        await _localStorage.RemoveItemAsync(TokenKey);
        await _localStorage.RemoveItemAsync(UserKey);
    }

    public async Task<UserDTO?> GetCurrentUserAsync()
    {
        try
        {
            return await _localStorage.GetItemAsync<UserDTO>(UserKey);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await GetTokenAsync();
        return !string.IsNullOrEmpty(token);
    }

    public async Task<string?> GetTokenAsync()
    {
        try
        {
            return await _localStorage.GetItemAsStringAsync(TokenKey);
        }
        catch
        {
            return null;
        }
    }
}

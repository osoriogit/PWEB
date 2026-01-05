using System.Net.Http.Json;
using System.Net.Http.Headers;
using Shared.DTOs;

namespace RCLAPI.Services;

public class EncomendaService : IEncomendaService
{
    private readonly HttpClient _httpClient;
    private readonly IAuthService _authService;

    public EncomendaService(HttpClient httpClient, IAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    private async Task SetAuthHeaderAsync()
    {
        var token = await _authService.GetTokenAsync();
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<List<EncomendaDTO>> GetMinhasEncomendasAsync()
    {
        try
        {
            await SetAuthHeaderAsync();
            var result = await _httpClient.GetFromJsonAsync<List<EncomendaDTO>>("api/encomendas/minhas");
            return result ?? new List<EncomendaDTO>();
        }
        catch
        {
            return new List<EncomendaDTO>();
        }
    }

    public async Task<EncomendaDTO?> GetEncomendaAsync(int id)
    {
        try
        {
            await SetAuthHeaderAsync();
            return await _httpClient.GetFromJsonAsync<EncomendaDTO>($"api/encomendas/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<EncomendaDTO> CreateEncomendaAsync(EncomendaCreateDTO dto)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.PostAsJsonAsync("api/encomendas", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<EncomendaDTO>() ?? throw new Exception("Failed to create encomenda");
    }

    public async Task<List<EncomendaDTO>> GetMinhasVendasAsync()
    {
        try
        {
            await SetAuthHeaderAsync();
            var result = await _httpClient.GetFromJsonAsync<List<EncomendaDTO>>("api/encomendas/minhas-vendas");
            return result ?? new List<EncomendaDTO>();
        }
        catch
        {
            return new List<EncomendaDTO>();
        }
    }
}

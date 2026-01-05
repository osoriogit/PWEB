using System.Net.Http.Json;
using System.Net.Http.Headers;
using Shared.DTOs;

namespace RCLAPI.Services;

public class ProdutoService : IProdutoService
{
    private readonly HttpClient _httpClient;
    private readonly IAuthService _authService;

    public ProdutoService(HttpClient httpClient, IAuthService authService)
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

    public async Task<List<ProdutoDTO>> GetProdutosAsync(int? categoriaId = null, int? paisId = null, int? temaId = null, string? tipo = null, string? modoDisponibilizacao = null)
    {
        try
        {
            var queryParams = new List<string>();
            if (categoriaId.HasValue) queryParams.Add($"categoriaId={categoriaId}");
            if (paisId.HasValue) queryParams.Add($"paisId={paisId}");
            if (temaId.HasValue) queryParams.Add($"temaId={temaId}");
            if (!string.IsNullOrEmpty(tipo)) queryParams.Add($"tipo={tipo}");
            if (!string.IsNullOrEmpty(modoDisponibilizacao)) queryParams.Add($"modoDisponibilizacao={modoDisponibilizacao}");

            var query = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
            var result = await _httpClient.GetFromJsonAsync<List<ProdutoDTO>>($"api/produtos{query}");
            return result ?? new List<ProdutoDTO>();
        }
        catch
        {
            return new List<ProdutoDTO>();
        }
    }

    public async Task<ProdutoDTO?> GetProdutoAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<ProdutoDTO>($"api/produtos/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<ProdutoDTO?> GetProdutoDestaqueAsync()
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<ProdutoDTO>("api/produtos/destaque");
        }
        catch
        {
            return null;
        }
    }

    public async Task<ProdutoDTO> CreateProdutoAsync(ProdutoCreateDTO dto)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.PostAsJsonAsync("api/produtos", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProdutoDTO>() ?? throw new Exception("Failed to create produto");
    }

    public async Task<ProdutoDTO> UpdateProdutoAsync(int id, ProdutoCreateDTO dto)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.PutAsJsonAsync($"api/produtos/{id}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProdutoDTO>() ?? throw new Exception("Failed to update produto");
    }

    public async Task<bool> DeleteProdutoAsync(int id)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.DeleteAsync($"api/produtos/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<ProdutoDTO>> GetMeusProdutosAsync()
    {
        try
        {
            await SetAuthHeaderAsync();
            var result = await _httpClient.GetFromJsonAsync<List<ProdutoDTO>>("api/produtos/meus");
            return result ?? new List<ProdutoDTO>();
        }
        catch
        {
            return new List<ProdutoDTO>();
        }
    }
}

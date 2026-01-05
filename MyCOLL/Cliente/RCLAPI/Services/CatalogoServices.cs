using System.Net.Http.Json;
using Shared.DTOs;

namespace RCLAPI.Services;

public class CategoriaService : ICategoriaService
{
    private readonly HttpClient _httpClient;

    public CategoriaService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CategoriaDTO>> GetCategoriasAsync()
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<List<CategoriaDTO>>("api/categorias");
            return result ?? new List<CategoriaDTO>();
        }
        catch
        {
            return new List<CategoriaDTO>();
        }
    }

    public async Task<CategoriaDTO?> GetCategoriaAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<CategoriaDTO>($"api/categorias/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<CategoriaDTO>> GetSubCategoriasAsync(int categoriaId)
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<List<CategoriaDTO>>($"api/categorias/{categoriaId}/subcategorias");
            return result ?? new List<CategoriaDTO>();
        }
        catch
        {
            return new List<CategoriaDTO>();
        }
    }
}

public class PaisService : IPaisService
{
    private readonly HttpClient _httpClient;

    public PaisService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<PaisDTO>> GetPaisesAsync()
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<List<PaisDTO>>("api/paises");
            return result ?? new List<PaisDTO>();
        }
        catch
        {
            return new List<PaisDTO>();
        }
    }

    public async Task<PaisDTO?> GetPaisAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<PaisDTO>($"api/paises/{id}");
        }
        catch
        {
            return null;
        }
    }
}

public class TemaService : ITemaService
{
    private readonly HttpClient _httpClient;

    public TemaService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<TemaDTO>> GetTemasAsync()
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<List<TemaDTO>>("api/temas");
            return result ?? new List<TemaDTO>();
        }
        catch
        {
            return new List<TemaDTO>();
        }
    }

    public async Task<TemaDTO?> GetTemaAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<TemaDTO>($"api/temas/{id}");
        }
        catch
        {
            return null;
        }
    }
}

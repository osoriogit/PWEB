using Shared.DTOs;

namespace RCLAPI.Services;

public interface ICategoriaService
{
    Task<List<CategoriaDTO>> GetCategoriasAsync();
    Task<CategoriaDTO?> GetCategoriaAsync(int id);
    Task<List<CategoriaDTO>> GetSubCategoriasAsync(int categoriaId);
}

public interface IPaisService
{
    Task<List<PaisDTO>> GetPaisesAsync();
    Task<PaisDTO?> GetPaisAsync(int id);
}

public interface ITemaService
{
    Task<List<TemaDTO>> GetTemasAsync();
    Task<TemaDTO?> GetTemaAsync(int id);
}

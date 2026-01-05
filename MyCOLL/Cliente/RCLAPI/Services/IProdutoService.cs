using Shared.DTOs;

namespace RCLAPI.Services;

public interface IProdutoService
{
    Task<List<ProdutoDTO>> GetProdutosAsync(int? categoriaId = null, int? paisId = null, int? temaId = null, string? tipo = null, string? modoDisponibilizacao = null);
    Task<ProdutoDTO?> GetProdutoAsync(int id);
    Task<ProdutoDTO?> GetProdutoDestaqueAsync();
    Task<ProdutoDTO> CreateProdutoAsync(ProdutoCreateDTO dto);
    Task<ProdutoDTO> UpdateProdutoAsync(int id, ProdutoCreateDTO dto);
    Task<bool> DeleteProdutoAsync(int id);
    Task<List<ProdutoDTO>> GetMeusProdutosAsync();
}

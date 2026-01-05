using Shared.DTOs;

namespace RCLCompras.Services;

public class CartItem
{
    public int ProdutoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? ImagemUrl { get; set; }
    public decimal PrecoUnitario { get; set; }
    public int Quantidade { get; set; } = 1;
    public decimal Subtotal => PrecoUnitario * Quantidade;
}

public interface ICarrinhoService
{
    event Action? OnChange;
    Task<List<CartItem>> GetItemsAsync();
    Task AddItemAsync(ProdutoDTO produto, int quantidade = 1);
    Task RemoveItemAsync(int produtoId);
    Task UpdateQuantidadeAsync(int produtoId, int quantidade);
    Task ClearAsync();
    Task<int> GetItemCountAsync();
    Task<decimal> GetTotalAsync();
}

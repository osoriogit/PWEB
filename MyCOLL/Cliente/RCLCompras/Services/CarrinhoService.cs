using Blazored.LocalStorage;
using Shared.DTOs;

namespace RCLCompras.Services;

public class CarrinhoService : ICarrinhoService
{
    private readonly ILocalStorageService _localStorage;
    private const string CartKey = "cart";

    public event Action? OnChange;

    public CarrinhoService(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    public async Task<List<CartItem>> GetItemsAsync()
    {
        try
        {
            var items = await _localStorage.GetItemAsync<List<CartItem>>(CartKey);
            return items ?? new List<CartItem>();
        }
        catch
        {
            return new List<CartItem>();
        }
    }

    public async Task AddItemAsync(ProdutoDTO produto, int quantidade = 1)
    {
        var items = await GetItemsAsync();
        var existingItem = items.FirstOrDefault(i => i.ProdutoId == produto.Id);

        if (existingItem != null)
        {
            existingItem.Quantidade += quantidade;
        }
        else
        {
            items.Add(new CartItem
            {
                ProdutoId = produto.Id,
                Nome = produto.Nome,
                ImagemUrl = produto.ImagemUrl,
                PrecoUnitario = produto.PrecoFinal,
                Quantidade = quantidade
            });
        }

        await _localStorage.SetItemAsync(CartKey, items);
        OnChange?.Invoke();
    }

    public async Task RemoveItemAsync(int produtoId)
    {
        var items = await GetItemsAsync();
        items.RemoveAll(i => i.ProdutoId == produtoId);
        await _localStorage.SetItemAsync(CartKey, items);
        OnChange?.Invoke();
    }

    public async Task UpdateQuantidadeAsync(int produtoId, int quantidade)
    {
        var items = await GetItemsAsync();
        var item = items.FirstOrDefault(i => i.ProdutoId == produtoId);

        if (item != null)
        {
            if (quantidade <= 0)
            {
                items.Remove(item);
            }
            else
            {
                item.Quantidade = quantidade;
            }
        }

        await _localStorage.SetItemAsync(CartKey, items);
        OnChange?.Invoke();
    }

    public async Task ClearAsync()
    {
        await _localStorage.RemoveItemAsync(CartKey);
        OnChange?.Invoke();
    }

    public async Task<int> GetItemCountAsync()
    {
        var items = await GetItemsAsync();
        return items.Sum(i => i.Quantidade);
    }

    public async Task<decimal> GetTotalAsync()
    {
        var items = await GetItemsAsync();
        return items.Sum(i => i.Subtotal);
    }
}

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shared.Models;

namespace Shared.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Pais> Paises => Set<Pais>();
    public DbSet<Tema> Temas => Set<Tema>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Encomenda> Encomendas => Set<Encomenda>();
    public DbSet<ItemEncomenda> ItensEncomenda => Set<ItemEncomenda>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Categoria - Self-referencing relationship
        builder.Entity<Categoria>()
            .HasOne(c => c.CategoriaPai)
            .WithMany(c => c.SubCategorias)
            .HasForeignKey(c => c.CategoriaPaiId)
            .OnDelete(DeleteBehavior.Restrict);

        // Produto - Categoria
        builder.Entity<Produto>()
            .HasOne(p => p.Categoria)
            .WithMany(c => c.Produtos)
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Produto - Pais
        builder.Entity<Produto>()
            .HasOne(p => p.Pais)
            .WithMany(pa => pa.Produtos)
            .HasForeignKey(p => p.PaisId)
            .OnDelete(DeleteBehavior.SetNull);

        // Produto - Tema
        builder.Entity<Produto>()
            .HasOne(p => p.Tema)
            .WithMany(t => t.Produtos)
            .HasForeignKey(p => p.TemaId)
            .OnDelete(DeleteBehavior.SetNull);

        // Produto - Fornecedor
        builder.Entity<Produto>()
            .HasOne(p => p.Fornecedor)
            .WithMany(u => u.ProdutosFornecidos)
            .HasForeignKey(p => p.FornecedorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Encomenda - Cliente
        builder.Entity<Encomenda>()
            .HasOne(e => e.Cliente)
            .WithMany(u => u.Encomendas)
            .HasForeignKey(e => e.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // ItemEncomenda - Encomenda
        builder.Entity<ItemEncomenda>()
            .HasOne(i => i.Encomenda)
            .WithMany(e => e.Itens)
            .HasForeignKey(i => i.EncomendaId)
            .OnDelete(DeleteBehavior.Cascade);

        // ItemEncomenda - Produto
        builder.Entity<ItemEncomenda>()
            .HasOne(i => i.Produto)
            .WithMany(p => p.ItensEncomenda)
            .HasForeignKey(i => i.ProdutoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.Entity<Produto>()
            .HasIndex(p => p.Estado);

        builder.Entity<Produto>()
            .HasIndex(p => p.ModoDisponibilizacao);

        builder.Entity<Encomenda>()
            .HasIndex(e => e.Estado);

        builder.Entity<Encomenda>()
            .HasIndex(e => e.DataEncomenda);
    }
}

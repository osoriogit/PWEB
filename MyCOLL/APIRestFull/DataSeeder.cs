using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.Data;
using Shared.Models;

namespace APIRestFull;

public static class DataSeeder
{
    public static async Task SeedDataAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Seed Roles
        string[] roles = { "Administrador", "Funcionario", "Cliente", "Fornecedor" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Seed Admin
        var adminEmail = "admin@mycoll.pt";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                Nome = "Administrador",
                Apelido = "Sistema",
                Estado = "Activo",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "Admin123!");
            await userManager.AddToRoleAsync(admin, "Administrador");
        }

        // Seed Funcionario
        var funcEmail = "funcionario@mycoll.pt";
        if (await userManager.FindByEmailAsync(funcEmail) == null)
        {
            var func = new ApplicationUser
            {
                UserName = funcEmail,
                Email = funcEmail,
                Nome = "João",
                Apelido = "Funcionário",
                Estado = "Activo",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(func, "Func123!");
            await userManager.AddToRoleAsync(func, "Funcionario");
        }

        // Seed Fornecedor
        var fornEmail = "fornecedor@mycoll.pt";
        ApplicationUser? fornecedor = null;
        if (await userManager.FindByEmailAsync(fornEmail) == null)
        {
            fornecedor = new ApplicationUser
            {
                UserName = fornEmail,
                Email = fornEmail,
                Nome = "Maria",
                Apelido = "Silva",
                NomeEmpresa = "Colecionáveis Silva Lda",
                DescricaoEmpresa = "Especialistas em moedas e selos antigos",
                Estado = "Activo",
                EmailConfirmed = true,
                Morada = "Rua das Flores, 123",
                CodigoPostal = "3000-001",
                Cidade = "Coimbra",
                Pais = "Portugal",
                NIF = "123456789"
            };
            await userManager.CreateAsync(fornecedor, "Forn123!");
            await userManager.AddToRoleAsync(fornecedor, "Fornecedor");
        }
        else
        {
            fornecedor = await userManager.FindByEmailAsync(fornEmail);
        }

        // Seed Cliente
        var clienteEmail = "cliente@mycoll.pt";
        if (await userManager.FindByEmailAsync(clienteEmail) == null)
        {
            var cliente = new ApplicationUser
            {
                UserName = clienteEmail,
                Email = clienteEmail,
                Nome = "António",
                Apelido = "Costa",
                Estado = "Activo",
                EmailConfirmed = true,
                Morada = "Av. Central, 456",
                CodigoPostal = "4000-001",
                Cidade = "Porto",
                Pais = "Portugal",
                NIF = "987654321"
            };
            await userManager.CreateAsync(cliente, "Cliente123!");
            await userManager.AddToRoleAsync(cliente, "Cliente");
        }

        // Seed Categorias
        if (!await context.Categorias.AnyAsync())
        {
            var categorias = new List<Categoria>
            {
                new Categoria { Nome = "Moedas", Descricao = "Moedas de coleção de todo o mundo", ImagemUrl = "https://via.placeholder.com/150?text=Moedas", Activo = true },
                new Categoria { Nome = "Selos", Descricao = "Selos raros e comuns de diversos países", ImagemUrl = "https://via.placeholder.com/150?text=Selos", Activo = true },
                new Categoria { Nome = "Carteiras de Fósforos", Descricao = "Carteiras de fósforos antigas e modernas", ImagemUrl = "https://via.placeholder.com/150?text=Fosforos", Activo = true },
                new Categoria { Nome = "Pacotes de Açúcar", Descricao = "Pacotes de açúcar colecionáveis", ImagemUrl = "https://via.placeholder.com/150?text=Acucar", Activo = true },
                new Categoria { Nome = "Complementos", Descricao = "Álbuns, caixas e outros acessórios", ImagemUrl = "https://via.placeholder.com/150?text=Complementos", Activo = true }
            };
            context.Categorias.AddRange(categorias);
            await context.SaveChangesAsync();
        }

        // Seed Paises
        if (!await context.Paises.AnyAsync())
        {
            var paises = new List<Pais>
            {
                new Pais { Nome = "Portugal", CodigoISO = "PT", BandeiraUrl = "https://via.placeholder.com/50?text=PT", Activo = true },
                new Pais { Nome = "Espanha", CodigoISO = "ES", BandeiraUrl = "https://via.placeholder.com/50?text=ES", Activo = true },
                new Pais { Nome = "França", CodigoISO = "FR", BandeiraUrl = "https://via.placeholder.com/50?text=FR", Activo = true },
                new Pais { Nome = "Alemanha", CodigoISO = "DE", BandeiraUrl = "https://via.placeholder.com/50?text=DE", Activo = true },
                new Pais { Nome = "Itália", CodigoISO = "IT", BandeiraUrl = "https://via.placeholder.com/50?text=IT", Activo = true },
                new Pais { Nome = "Reino Unido", CodigoISO = "GB", BandeiraUrl = "https://via.placeholder.com/50?text=GB", Activo = true },
                new Pais { Nome = "Brasil", CodigoISO = "BR", BandeiraUrl = "https://via.placeholder.com/50?text=BR", Activo = true },
                new Pais { Nome = "Estados Unidos", CodigoISO = "US", BandeiraUrl = "https://via.placeholder.com/50?text=US", Activo = true }
            };
            context.Paises.AddRange(paises);
            await context.SaveChangesAsync();
        }

        // Seed Temas
        if (!await context.Temas.AnyAsync())
        {
            var temas = new List<Tema>
            {
                new Tema { Nome = "Natureza", Descricao = "Animais, plantas e paisagens", ImagemUrl = "https://via.placeholder.com/150?text=Natureza", Activo = true },
                new Tema { Nome = "Desporto", Descricao = "Eventos desportivos e atletas", ImagemUrl = "https://via.placeholder.com/150?text=Desporto", Activo = true },
                new Tema { Nome = "História", Descricao = "Eventos históricos e personalidades", ImagemUrl = "https://via.placeholder.com/150?text=Historia", Activo = true },
                new Tema { Nome = "Arte", Descricao = "Obras de arte e artistas", ImagemUrl = "https://via.placeholder.com/150?text=Arte", Activo = true },
                new Tema { Nome = "Ciência", Descricao = "Descobertas científicas e inventores", ImagemUrl = "https://via.placeholder.com/150?text=Ciencia", Activo = true },
                new Tema { Nome = "Transportes", Descricao = "Veículos e meios de transporte", ImagemUrl = "https://via.placeholder.com/150?text=Transportes", Activo = true }
            };
            context.Temas.AddRange(temas);
            await context.SaveChangesAsync();
        }

        // Seed Produtos
        if (!await context.Produtos.AnyAsync() && fornecedor != null)
        {
            var categorias = await context.Categorias.ToListAsync();
            var paises = await context.Paises.ToListAsync();
            var temas = await context.Temas.ToListAsync();

            var catMoedas = categorias.First(c => c.Nome == "Moedas");
            var catSelos = categorias.First(c => c.Nome == "Selos");
            var catFosforos = categorias.First(c => c.Nome == "Carteiras de Fósforos");
            var catAcucar = categorias.First(c => c.Nome == "Pacotes de Açúcar");
            var catComplementos = categorias.First(c => c.Nome == "Complementos");

            var portugal = paises.First(p => p.Nome == "Portugal");
            var espanha = paises.First(p => p.Nome == "Espanha");
            var franca = paises.First(p => p.Nome == "França");

            var natureza = temas.First(t => t.Nome == "Natureza");
            var historia = temas.First(t => t.Nome == "História");
            var desporto = temas.First(t => t.Nome == "Desporto");

            var produtos = new List<Produto>
            {
                // Moedas
                new Produto
                {
                    Nome = "Moeda 2€ Comemorativa Portugal 2024",
                    Descricao = "Moeda comemorativa de 2 euros de Portugal, edição especial de 2024",
                    PrecoBase = 15.00m,
                    PercentagemLucro = 10,
                    Stock = 50,
                    ImagemUrl = "https://via.placeholder.com/300x200?text=Moeda+2E+PT",
                    Tipo = "Coleccionavel",
                    ModoDisponibilizacao = "Venda",
                    Estado = "Activo",
                    Condicao = "Novo",
                    Ano = 2024,
                    CategoriaId = catMoedas.Id,
                    PaisId = portugal.Id,
                    TemaId = historia.Id,
                    FornecedorId = fornecedor.Id,
                    DataActivacao = DateTime.UtcNow
                },
                new Produto
                {
                    Nome = "Moeda Antiga Espanha 1950",
                    Descricao = "Peseta espanhola de 1950 em bom estado de conservação",
                    PrecoBase = 25.00m,
                    PercentagemLucro = 15,
                    Stock = 10,
                    ImagemUrl = "https://via.placeholder.com/300x200?text=Peseta+1950",
                    Tipo = "Coleccionavel",
                    ModoDisponibilizacao = "Venda",
                    Estado = "Activo",
                    Condicao = "Usado",
                    Ano = 1950,
                    CategoriaId = catMoedas.Id,
                    PaisId = espanha.Id,
                    TemaId = historia.Id,
                    FornecedorId = fornecedor.Id,
                    DataActivacao = DateTime.UtcNow
                },
                // Selos
                new Produto
                {
                    Nome = "Selo Fauna Portuguesa - Lince Ibérico",
                    Descricao = "Selo comemorativo com o lince ibérico, espécie protegida",
                    PrecoBase = 5.00m,
                    PercentagemLucro = 20,
                    Stock = 100,
                    ImagemUrl = "https://via.placeholder.com/300x200?text=Selo+Lince",
                    Tipo = "Coleccionavel",
                    ModoDisponibilizacao = "Venda",
                    Estado = "Activo",
                    Condicao = "Novo",
                    Ano = 2023,
                    CategoriaId = catSelos.Id,
                    PaisId = portugal.Id,
                    TemaId = natureza.Id,
                    FornecedorId = fornecedor.Id,
                    DataActivacao = DateTime.UtcNow
                },
                new Produto
                {
                    Nome = "Coleção Selos França 1960-1970",
                    Descricao = "Coleção completa de selos franceses da década de 60",
                    PrecoBase = 150.00m,
                    PercentagemLucro = 12,
                    Stock = 5,
                    ImagemUrl = "https://via.placeholder.com/300x200?text=Selos+FR+60s",
                    Tipo = "Coleccionavel",
                    ModoDisponibilizacao = "Venda",
                    Estado = "Activo",
                    Condicao = "Usado",
                    Ano = 1970,
                    CategoriaId = catSelos.Id,
                    PaisId = franca.Id,
                    TemaId = historia.Id,
                    FornecedorId = fornecedor.Id,
                    DataActivacao = DateTime.UtcNow
                },
                // Carteiras de Fósforos
                new Produto
                {
                    Nome = "Carteira Fósforos Vintage - Café A Brasileira",
                    Descricao = "Carteira de fósforos publicitária do histórico Café A Brasileira",
                    PrecoBase = 8.00m,
                    PercentagemLucro = 25,
                    Stock = 20,
                    ImagemUrl = "https://via.placeholder.com/300x200?text=Fosforos+Brasileira",
                    Tipo = "Coleccionavel",
                    ModoDisponibilizacao = "Venda",
                    Estado = "Activo",
                    Condicao = "Usado",
                    Ano = 1975,
                    CategoriaId = catFosforos.Id,
                    PaisId = portugal.Id,
                    TemaId = historia.Id,
                    FornecedorId = fornecedor.Id,
                    DataActivacao = DateTime.UtcNow
                },
                // Pacotes de Açúcar
                new Produto
                {
                    Nome = "Pacote Açúcar - Expo 98",
                    Descricao = "Pacote de açúcar comemorativo da Expo 98 em Lisboa",
                    PrecoBase = 3.00m,
                    PercentagemLucro = 30,
                    Stock = 45,
                    ImagemUrl = "https://via.placeholder.com/300x200?text=Acucar+Expo98",
                    Tipo = "Coleccionavel",
                    ModoDisponibilizacao = "Venda",
                    Estado = "Activo",
                    Condicao = "Novo",
                    Ano = 1998,
                    CategoriaId = catAcucar.Id,
                    PaisId = portugal.Id,
                    TemaId = historia.Id,
                    FornecedorId = fornecedor.Id,
                    DataActivacao = DateTime.UtcNow
                },
                // Complementos
                new Produto
                {
                    Nome = "Álbum para Moedas - 200 espaços",
                    Descricao = "Álbum de qualidade premium para guardar moedas de coleção",
                    PrecoBase = 35.00m,
                    PercentagemLucro = 20,
                    Stock = 30,
                    ImagemUrl = "https://via.placeholder.com/300x200?text=Album+Moedas",
                    Tipo = "Complemento",
                    ModoDisponibilizacao = "Venda",
                    Estado = "Activo",
                    Condicao = "Novo",
                    Ano = 2024,
                    CategoriaId = catComplementos.Id,
                    PaisId = null,
                    TemaId = null,
                    FornecedorId = fornecedor.Id,
                    DataActivacao = DateTime.UtcNow
                },
                new Produto
                {
                    Nome = "Lupa Profissional 10x",
                    Descricao = "Lupa de aumento profissional para análise de selos e moedas",
                    PrecoBase = 22.00m,
                    PercentagemLucro = 18,
                    Stock = 25,
                    ImagemUrl = "https://via.placeholder.com/300x200?text=Lupa+10x",
                    Tipo = "Complemento",
                    ModoDisponibilizacao = "Venda",
                    Estado = "Activo",
                    Condicao = "Novo",
                    Ano = 2024,
                    CategoriaId = catComplementos.Id,
                    PaisId = null,
                    TemaId = null,
                    FornecedorId = fornecedor.Id,
                    DataActivacao = DateTime.UtcNow
                },
                // Produto só para listagem (não à venda)
                new Produto
                {
                    Nome = "Moeda Rara Portugal 1640 - Restauração",
                    Descricao = "Moeda histórica da Restauração da Independência - apenas para exibição",
                    PrecoBase = 0,
                    PercentagemLucro = 0,
                    Stock = 1,
                    ImagemUrl = "https://via.placeholder.com/300x200?text=Moeda+1640",
                    Tipo = "Coleccionavel",
                    ModoDisponibilizacao = "Listagem",
                    Estado = "Activo",
                    Condicao = "Usado",
                    Ano = 1640,
                    CategoriaId = catMoedas.Id,
                    PaisId = portugal.Id,
                    TemaId = historia.Id,
                    FornecedorId = fornecedor.Id,
                    DataActivacao = DateTime.UtcNow
                },
                // Produto pendente
                new Produto
                {
                    Nome = "Selo Euro 2024",
                    Descricao = "Selo comemorativo do Euro 2024 - aguarda aprovação",
                    PrecoBase = 4.50m,
                    PercentagemLucro = 0,
                    Stock = 50,
                    ImagemUrl = "https://via.placeholder.com/300x200?text=Selo+Euro2024",
                    Tipo = "Coleccionavel",
                    ModoDisponibilizacao = "Venda",
                    Estado = "Pendente",
                    Condicao = "Novo",
                    Ano = 2024,
                    CategoriaId = catSelos.Id,
                    PaisId = portugal.Id,
                    TemaId = desporto.Id,
                    FornecedorId = fornecedor.Id
                }
            };

            context.Produtos.AddRange(produtos);
            await context.SaveChangesAsync();
        }

        Console.WriteLine("? Base de dados populada com sucesso!");
    }
}

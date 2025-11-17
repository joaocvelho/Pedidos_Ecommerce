using Microsoft.EntityFrameworkCore;
using PedidosEcommerce.Models;  
using System.Collections.Generic;

namespace PedidosEcommerce.DataContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {

        }
        
            public DbSet<ClienteModel> Clientes { get; set; } 
            public DbSet<ProdutoModel> Produtos { get; set; }
            public DbSet<PedidoModel> Pedidos { get; set; } 
            public List<HistoricoModel> Historico { get; set; } 

        public AppDbContext()
        {
            // Dados para teste
            Clientes.Add(new ClienteModel { Id = 1, Nome = "Jeniffer", CPF = "134.521.857-82" });
            Produtos.Add(new ProdutoModel { Id = 105, Nome = "Notebook", Preco = 3500 });
            Produtos.Add(new ProdutoModel { Id = 303, Nome = "HeadPhone", Preco = 200 });

            Clientes.Add(new ClienteModel { Id = 2, Nome = "Érica", CPF = "195.548.697-35" });
            Produtos.Add(new ProdutoModel { Id = 126, Nome = "Iphone 14", Preco = 4500 });
            Produtos.Add(new ProdutoModel { Id = 314, Nome = "Óculos de sol", Preco = 300 });

            Clientes.Add(new ClienteModel { Id = 3, Nome = "João", CPF = "183.579.843-58" });
            Produtos.Add(new ProdutoModel { Id = 114, Nome = "TV 50 polegadas", Preco = 3500 });
            Produtos.Add(new ProdutoModel { Id = 322, Nome = "Mala de viagem", Preco = 400 });
        }

    }
}

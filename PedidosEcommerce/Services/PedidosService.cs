using System;
using PedidosEcommerce.DataContext;
using PedidosEcommerce.Models;
using PedidosEcommerce.Services;
using PedidosEcommerce.Enum;
using System.Collections.Generic;   
using System.Linq;
using PedidosEcommerce.Interfaces;

namespace PedidosEcommerce.Services
{
    public class PedidosService : IPedidoInterface
    {
        private readonly AppDbContext _context;
        private readonly HistoricoService _historicoService;
        private AppDbContext context;

        public PedidosService(AppDbContext dataStore, HistoricoService historicoService)
        {
            _context = context;
            _historicoService = historicoService;
        }

        public PedidoModel GetById(int id) => _context.Pedidos.FirstOrDefault(p => p.Id == id);

        // Uso de LINQ para listar por status
        public List<PedidoModel> ListByStatus(StatusPedidoEnum status) =>
            _context.Pedidos.Where(p => p.Status == status).ToList();

        public PedidoModel CriarPedido(int clienteId, List<int> produtoIds)
        {
            var cliente = _context.Clientes.FirstOrDefault(c => c.Id == clienteId) ??
                throw new Exception("Cliente não encontrado.");

            // Uso de LINQ para buscar produtos
            var produtos = _context.Produtos.Where(p => produtoIds.Contains(p.Id)).ToList();
            if (produtos.Count != produtoIds.Count) throw new Exception("Alguns produtos não foram encontrados.");

            var pedido = new PedidoModel
            {
                Id = _context.Pedidos.Count + 1,
                Cliente = cliente,
                ListaProdutos = produtos
            };

            _context.Pedidos.Add(pedido);
            _historicoService.RegistrarHistorico("Pedido", pedido.Id, "Criacao", $"Pedido criado com {produtos.Count} itens. Total: {pedido.ValorTotal:C}");

            return pedido;
        }

        public void PagarPedido(int pedidoId)
        {
            var pedido = GetById(pedidoId) ?? throw new Exception("Pedido não encontrado.");

            pedido.Pagar(); 
            
            // Aplica regra de negócio
            _historicoService.RegistrarHistorico("Pedido", pedidoId, "Pagamento", "Pedido alterado para status Pago.");
        }

        public void CancelarPedido(int pedidoId)
        {
            var pedido = GetById(pedidoId) ?? throw new Exception("Pedido não encontrado.");

            pedido.Cancelar(); 
            
            // Aplica regra de negócio
            _historicoService.RegistrarHistorico("Pedido", pedidoId, "Cancelamento", "Pedido alterado para status Cancelado.");
        }
    }
}

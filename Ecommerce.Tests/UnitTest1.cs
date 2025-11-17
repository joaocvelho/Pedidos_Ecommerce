using System;
using PedidosEcommerce.Models;
using PedidosEcommerce.Services;
using PedidosEcommerce.Interfaces;
using System.Linq;
using Xunit;

namespace Ecommerce.Tests;

public class PedidoServiceTests
{
    [Fact]
    public void PagarPedido_StatusCriado_DeveAlterarParaPago()
    {
        // Arrange
        var dataStore = new InMemoryDataStore();
        var historicoService = new HistoricoService(dataStore);
        var pedidoService = new PedidoService(dataStore, historicoService);

        // Criar um pedido inicial
        var pedido = pedidoService.CriarPedido(1, new System.Collections.Generic.List<int> { 101 });

        // Act
        pedidoService.PagarPedido(pedido.Id);

        // Assert
        var pedidoPago = pedidoService.GetById(pedido.Id);
        Assert.Equal(StatusPedido.Pago, pedidoPago.Status);
        // Verificar se o histórico foi registrado (opcional)
        Assert.True(dataStore.Historicos.Any(h => h.Acao == "Pagamento"));
    }

    [Fact]
    public void CancelarPedido_StatusPago_DeveLancarExcecao()
    {
        // Arrange
        var dataStore = new InMemoryDataStore();
        var historicoService = new HistoricoService(dataStore);
        var pedidoService = new PedidoService(dataStore, historicoService);
        var pedido = pedidoService.CriarPedido(1, new System.Collections.Generic.List<int> { 101 });
        pedidoService.PagarPedido(pedido.Id); // Paga o pedido primeiro

        // Act & Assert
        // A regra de negócio define que pedidos pagos não podem ser cancelados
        var exception = Assert.Throws<InvalidOperationException>(() => pedidoService.CancelarPedido(pedido.Id));
        Assert.Equal("Pedidos pagos não podem ser cancelados.", exception.Message);
    }
}

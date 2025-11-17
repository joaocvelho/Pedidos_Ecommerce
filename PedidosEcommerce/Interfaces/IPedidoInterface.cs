using PedidosEcommerce.Enum;
using PedidosEcommerce.Models;
using System.Collections.Generic;   

namespace PedidosEcommerce.Interfaces
{
    public interface IPedidoInterface
    {
        PedidoModel GetById(int id);
        List<PedidoModel> ListByStatus(StatusPedidoEnum status);
        PedidoModel CriarPedido(int clienteId, List<int> produtoId);
        void PagarPedido(int pedidoId);
        void CancelarPedido(int pedidoId);
    }
}

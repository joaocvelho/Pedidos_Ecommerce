using PedidosEcommerce.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace PedidosEcommerce.Models
{
    public class PedidoModel
    {
        [Key]
        public int Id { get; set; }
        public ClienteModel Cliente { get; set; }
        public List<ProdutoModel> ListaProdutos { get; set; } = new List<ProdutoModel>();
        public DateTime DataPedido { get; set; } = DateTime.Now.ToLocalTime();
        public StatusPedidoEnum Status { get; private set; } = StatusPedidoEnum.Criado;

        // Calcula e mostra o valor total de um pedido
        public double ValorTotal => ListaProdutos.Sum(pre => pre.Preco);

        // Altera status para "Pago"
        public void Pagar()
        {
            if (Status == StatusPedidoEnum.Criado)
            {
                Status = StatusPedidoEnum.Pago;
            }
            else
            {
                throw new InvalidOperationException("Não é possível realizar o pagamento do pedido nessa situação");
            }
        }

        // Verficar se pedido pode ser cancelado (se não estiver pago)
        public void Cancelar()
        {
            if (Status != StatusPedidoEnum.Pago)
            {
                Status = StatusPedidoEnum.Cancelado;
            }
            else
            {
                throw new InvalidOperationException("Pedidos pagos não aceitam cancelamento.");
            }
        }
    }
}

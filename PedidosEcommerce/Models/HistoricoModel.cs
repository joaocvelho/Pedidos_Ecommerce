using System;

namespace PedidosEcommerce.Models
{
    public class HistoricoModel
    {
        public int Id { get; set; }
        public string Entidade { get; set; }
        public int EntidadeId { get; set; }
        public string Acao { get; set; }
        public DateTime Horario { get; set; } = DateTime.Now.ToLocalTime();
        public string Detalhes { get; set; }
    }
}

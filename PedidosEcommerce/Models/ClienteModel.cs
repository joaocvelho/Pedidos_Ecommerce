using System.ComponentModel.DataAnnotations;

namespace PedidosEcommerce.Models
{
    public class ClienteModel
    {
        [Key]
        public int Id { get; set; }
        public string Nome { get; set; }    
        public string CPF { get; set; } = string.Empty;
        public DateTime DataAlteracao { get; internal set; }
    }
}
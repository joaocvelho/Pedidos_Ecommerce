using System.ComponentModel.DataAnnotations;

namespace PedidosEcommerce.Models
{
    public class UsuarioModel
    {
        [Key]
        public int Id { get; set; }
        public string Nome { get; set; }  = string.Empty;
    }
}

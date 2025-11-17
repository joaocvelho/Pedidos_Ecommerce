using System.ComponentModel.DataAnnotations;

namespace PedidosEcommerce.Models
{
    public class ProdutoModel
    {
        [Key]
        public int Id { get; set; }
        public string Nome { get; set; } 
        public double Preco { get; set; }  
    }
}

using PedidosEcommerce.Models;
using System.Collections.Generic;


namespace PedidosEcommerce.Interfaces
{
    public interface IProdutoInterface
    {
        ProdutoModel GetById(int id);
        List<ProdutoModel> GetAll();
        void Add(ProdutoModel produto);
    }
}

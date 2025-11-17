using PedidosEcommerce.Models;
using System.Collections.Generic;   

namespace PedidosEcommerce.Interfaces
{
    public interface IHistoricoInterface
    {
        void RegistrarHistorico(string entidade, int entidadeId, string acao, string detalhes);
        List<HistoricoModel> GetHistoricoPorEntidade(string entidade, int entidadeId);
    }
}

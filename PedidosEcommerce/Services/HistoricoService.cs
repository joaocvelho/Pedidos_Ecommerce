using System;
using PedidosEcommerce.DataContext;
using PedidosEcommerce.Interfaces;
using PedidosEcommerce.Models;
using System.Collections.Generic;
using System.Linq;

namespace PedidosEcommerce.Services
{
    public class HistoricoService : IHistoricoInterface
    {
        private readonly AppDbContext _context;
        private readonly AppDbContext? context;

        public HistoricoService(AppDbContext dataStore)
        {
            _context = context;
        }

        public void RegistrarHistorico(string entidade, int entidadeId, string acao, string detalhes)
        {
            var historico = new HistoricoModel
            {
                Id = _context.Historico.Count + 1,
                Entidade = entidade,
                EntidadeId = entidadeId,
                Acao = acao,
                Detalhes = detalhes
            };
            _context.Historico.Add(historico);
        }

        // Exemplo de uso de LINQ
        public List<HistoricoModel> GetHistoricoPorEntidade(string entidade, int entidadeId)
        {
            return _context.Historico
                             .Where(hist => hist.Entidade == entidade && hist.EntidadeId == entidadeId)
                             .ToList();
        }
    }
}

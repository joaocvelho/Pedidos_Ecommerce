using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PedidosEcommerce.Enum;
using PedidosEcommerce.Interfaces;
using PedidosEcommerce.Models;
using PedidosEcommerce.Services;

namespace PedidosEcommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoInterface _pedidoInterface;
        private readonly IHistoricoInterface _historicoInterface;

        public PedidoController(IPedidoInterface pedidoService, IHistoricoInterface historicoService)
        {
            _pedidoInterface = pedidoService;
            _historicoInterface = historicoService;
        }

        [HttpGet("{id}")]
        public ActionResult<PedidoModel> GetPedido(int id)
        {
            var pedido = _pedidoInterface.GetById(id);
            if (pedido == null) return NotFound();
            return Ok(pedido);
        }

        // Endpoint para listar pedidos por status (ex: api/pedidos/status?s=1 para Pago)
        [HttpGet("status")]
        public ActionResult<IEnumerable<PedidoModel>> GetPedidosByStatus([FromQuery] StatusPedidoEnum s)
        {
            return Ok(_pedidoInterface.ListByStatus(s));
        }

        [HttpPost("criar")]
        public ActionResult<PedidoModel> CriarPedido([FromBody] CriarPedidoRequest request)
        {
            try
            {
                var novoPedido = _pedidoInterface.CriarPedido(request.ClienteId, request.ProdutoIds);
                return CreatedAtAction(nameof(GetPedido), new { id = novoPedido.Id }, novoPedido);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id}/pagar")]
        public IActionResult PagarPedido(int id)
        {
            try
            {
                _pedidoInterface.PagarPedido(id);
                return NoContent(); // 204 No Content (sucesso sem retorno)
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ... (Endpoints para ClientesController, ProdutosController similares)
    }

    // DTO (Data Transfer Object) para criar pedido
    public class CriarPedidoRequest
    {
        public int ClienteId { get; set; }
        public List<int> ProdutoIds { get; set; }
    }
}

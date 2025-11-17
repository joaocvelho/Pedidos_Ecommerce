using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PedidosEcommerce.Models;
using PedidosEcommerce.Services;
using System.Threading.Tasks;

namespace PedidosEcommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteInterface _clienteInterface;
        public ClientesController(IClienteInterface clienteInterface)
        {
            _clienteInterface = clienteInterface;
        }

        [HttpGet]
        public async Task<ActionResult<ServiceResponseModel<List<ClienteModel>>>> GetClientes()
        {
            return Ok(await _clienteInterface.GetClientes());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceResponseModel<ClienteModel>>> GetClienteById(int id)
        {
            ServiceResponseModel<ClienteModel> listaClientes = await _clienteInterface.GetClienteById(id);   

            return Ok(listaClientes);
        }

        [HttpPost]
        public async Task<ActionResult<ServiceResponseModel<List<ClienteModel>>>> CreateCliente(ClienteModel novoCliente)
        {          
            return Ok(await _clienteInterface.CreateCliente(novoCliente));
        }

        [HttpPut]
        public async Task<ActionResult<ServiceResponseModel<List<ClienteModel>>>> UpdateCliente(ClienteModel novoCliente)
        {
           ServiceResponseModel<List<ClienteModel>> listaClientes = await _clienteInterface.UpdateCliente(novoCliente);  

        return Ok(listaClientes);
        }

        [HttpDelete]

        public async Task<ActionResult<ServiceResponseModel<List<ClienteModel>>>> DeleteCliente(int id)
        {
            ServiceResponseModel<List<ClienteModel>> listaClientes = await _clienteInterface.DeleteCliente(id);

            return Ok(listaClientes);
        }
    }
}

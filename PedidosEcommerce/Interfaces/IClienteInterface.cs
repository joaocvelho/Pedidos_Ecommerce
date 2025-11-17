using PedidosEcommerce.Models;
using System.Collections.Generic;

namespace PedidosEcommerce.Services
{
    public interface IClienteInterface
    {
       Task<ServiceResponseModel<List<ClienteModel>>> GetClientes();
       Task<ServiceResponseModel<List<ClienteModel>>> CreateCliente(ClienteModel novoCliente);
       Task<ServiceResponseModel<ClienteModel>> GetClienteById(int id);   
       Task<ServiceResponseModel<List<ClienteModel>>> UpdateCliente(ClienteModel clienteAtualizado);
       Task<ServiceResponseModel<List<ClienteModel>>> DeleteCliente(int id);  
    }
}

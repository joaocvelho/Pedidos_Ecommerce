using Microsoft.EntityFrameworkCore;
using PedidosEcommerce.DataContext;
using PedidosEcommerce.Interfaces;
using PedidosEcommerce.Models;
using System.Collections.Generic;

namespace PedidosEcommerce.Services
{
    public class ClienteService : IClienteInterface
    {
        private readonly AppDbContext _context;
        public ClienteService(AppDbContext context)
        {
            _context = context;
        }

        public object novoCliente { get; private set; }

        public void Add(ClienteModel cliente)
        {
            throw new NotImplementedException();
        }

        public async Task<List<ClienteModel>> CreateCliente(ClienteModel novoCliente)
        {
            ServiceResponseModel<List<ClienteModel>> listaClientes = new ServiceResponseModel<List<ClienteModel>>();

            try
            {
                if(novoCliente == null)
                {
                    listaClientes.Dados = null;
                    listaClientes.Mensagem = "Informe os dados do cliente";
                    listaClientes.Sucesso = false;

                    return listaClientes;
                }
                _context.Clientes.Add(novoCliente);
                await _context.SaveChangesAsync();

                listaClientes.Dados =  _context.Clientes.ToList();
            }
            catch(Exception excep)
            {
                listaClientes.Mensagem = excep.Message;
                listaClientes.Sucesso = false;
            }

            return listaClientes;

        public async Task<ServiceResponseModel<List<ClienteModel>>> DeleteCliente(int id)
        {
            ServiceResponseModel<List<ClienteModel>> listaClientes = new ServiceResponseModel<List<ClienteModel>>();

            try 
            {
                ClienteModel cliente = _context.Clientes.FirstOrDefault(cli => cli.Id == id);

                if (novoCliente == null)
                {
                    listaClientes.Dados = null;
                    listaClientes.Mensagem = "Cliente não encontrado!";
                    listaClientes.Sucesso = false;

                    return listaClientes;
                }

                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();

                listaClientes.Dados = _context.Clientes.ToList();
            }
            catch(Exception excep)
            {
                listaClientes.Mensagem = excep.Message;
                listaClientes.Sucesso = false;
            }
            return listaClientes;

        }

        public List<ClienteModel> GetAll()
        {
            throw new NotImplementedException();
        }

        public ClienteModel GetById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<ClienteModel> GetClienteById(int id)
        {
            ServiceResponseModel<ClienteModel> listaClientes = new ServiceResponseModel<ClienteModel>();

            try
            {
                ClienteModel cliente = _context.Clientes.FirstOrDefault(cli => cli.Id == id);

                if(cliente == null)
                {
                    listaClientes.Dados = null;
                    listaClientes.Mensagem = "Cliente não foi encontrado";
                    listaClientes.Sucesso = false;
                }

                listaClientes.Dados = cliente;

            }catch(Exception excep)
            {
                listaClientes.Mensagem = excep.Message;
                listaClientes.Sucesso = false;
            }

            return listaClientes;
        }

        public async Task<List<ClienteModel>> GetClientes()
        {
            ServiceResponseModel<List<ClienteModel>> listaClientes = new ServiceResponseModel<List<ClienteModel>>();

            try 
            {
                listaClientes.Dados = _context.Clientes.ToList();

                if (listaClientes.Dados.Count == 0)
                {
                    listaClientes.Mensagem = "Nenhum dado foi encontrado";
                }
            }
            catch(Exception excep)
            {              
                listaClientes.Mensagem = excep.Message;
                listaClientes.Sucesso = false;
            }
            return listaClientes;

        public async Task<ServiceResponseModel<List<ClienteModel>>> UpdateCliente(ClienteModel clienteAtualizado)
        {
            ServiceResponseModel<List<ClienteModel>> listaClientes = new ServiceResponseModel<List<ClienteModel>>();

            try
            {
                ClienteModel cliente = _context.Clientes.AsNoTracking().FirstOrDefault(cli => cli.Id == clienteAtualizado.Id);

                if (cliente == null)
                {
                    listaClientes.Dados = null;
                    listaClientes.Mensagem = "Cliente não foi encontrado";
                    listaClientes.Sucesso = false;
                }

                cliente.DataAlteracao = DateTime.Now.ToLocalTime();

                _context.Clientes.Update(clienteAtualizado);
                await _context.SaveChangesAsync();

                listaClientes.Dados = _context.Clientes.ToList();
            }
            catch(Exception excep) 
            {
                listaClientes.Mensagem = excep.Message;
                listaClientes.Sucesso = false;
            }
        }

        Task<ServiceResponseModel<List<ClienteModel>>> IClienteInterface.CreateCliente(ClienteModel novoCliente)
        {
            throw new NotImplementedException();
        }

        Task<ServiceResponseModel<ClienteModel>> IClienteInterface.GetClienteById(int id)
        {
            throw new NotImplementedException();
        }

        Task<ServiceResponseModel<List<ClienteModel>>> IClienteInterface.GetClientes()
        {
            throw new NotImplementedException();
        }
    }
}

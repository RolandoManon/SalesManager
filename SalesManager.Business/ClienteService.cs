using Azure.Core;
using SalesManager.Data;
using SalesManager.Entities;

namespace SalesManager.Business
{
    public class ClienteService
    {
        private ClienteRepository _repository;

        public ClienteService()
        {
            _repository = new ClienteRepository();
        }

        public bool CrearCliente(Cliente cliente)
        {
            if (cliente == null)
                return false;

            if (string.IsNullOrWhiteSpace(cliente.Nombre) ||
                string.IsNullOrWhiteSpace(cliente.Email) ||
                string.IsNullOrWhiteSpace(cliente.Telefono))
                return false;

            _repository.Crear(cliente);
            return true;
        }

        public List<Cliente> ObtenerClientes()
        {
            return _repository.ObtenerTodos();
        }

        public bool ActualizarCliente(Cliente cliente)
        {
            if (cliente == null)
                return false;

            if (cliente.Id <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(cliente.Nombre) ||
                string.IsNullOrWhiteSpace(cliente.Email) ||
                string.IsNullOrWhiteSpace(cliente.Telefono))
                return false;

            _repository.Actualizar(cliente);
            return true;
        }

        public bool EliminarCliente(int id)
        {
            if (id <= 0)
                return false;

            _repository.Eliminar(id);
            return true;
        }

    
        
    }

}


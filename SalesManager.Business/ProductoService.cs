using System;
using SalesManager.Data;
using SalesManager.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesManager.Business
{
  

    namespace SalesManager.Business
    {
        public class ProductoService
        {
            private ProductoRepository _repository;

            public ProductoService()
            {
                _repository = new ProductoRepository();
            }

            public bool CrearProducto(Producto producto)
            {
                if (producto == null)
                    return false;

                if (string.IsNullOrWhiteSpace(producto.Nombre))
                    return false;

                if (producto.Precio <= 0)
                    return false;

                if (producto.Stock < 0)
                    return false;

                _repository.Crear(producto);
                return true;
            }

            public List<Producto> ObtenerProductos()
            {
                return _repository.ObtenerTodos();
            }

            public bool ActualizarProducto(Producto producto)
            {
                if (producto == null)
                    return false;
                if (producto.Id <= 0)
                    return false;
                if (string.IsNullOrWhiteSpace(producto.Nombre))
                    return false;
                if (producto.Precio <= 0)
                    return false;
                if (producto.Stock < 0)
                    return false;
                _repository.Actualizar(producto);
                return true;
            }

            public bool EliminarProducto(int id)
            {
                if (id <= 0)
                    return false;
                _repository.Eliminar(id);
                return true;
            }
        }
    }

}

using SalesManager.Data;
using SalesManager.Entities;

namespace SalesManager.Business
{
    public class DetalleVentaService
    {
        private DetalleVentaRepository _repository;
        private readonly ProductoRepository _productoRepository;
        private readonly VentaService _ventaService = new VentaService();
        public DetalleVentaService()
        {
            _repository = new DetalleVentaRepository();
            _productoRepository = new ProductoRepository();
           
        }

        public bool CrearDetalle(DetalleVenta detalle)
        {
            if (detalle == null)
                return false;

            if (detalle.VentaId <= 0 ||
                detalle.ProductoId <= 0 ||
                detalle.Cantidad <= 0)
                return false;

            int stockActual = _productoRepository.ObtenerStock(detalle.ProductoId);

            if (detalle.Cantidad > stockActual)
                return false;

            decimal precio = _productoRepository.ObtenerPrecio(detalle.ProductoId);

            if (precio <= 0)
                return false;

          
            detalle.PrecioUnitario = precio;

            _repository.Crear(detalle);
            _productoRepository.RestarStock(detalle.ProductoId, detalle.Cantidad);
            _ventaService.RecalcularTotal(detalle.VentaId);

            return true;
        }



    }
}

using SalesManager.Data;
using SalesManager.Entities;

namespace SalesManager.Business
{
    public class VentaService
    {
        private VentaRepository _repository;
        public VentaService()
        {
            _repository = new VentaRepository();
        }
        public bool CrearVenta(Venta venta)
        {
            if (venta == null)
                return false;
            if (venta.ClienteId <= 0 || venta.Fecha == default || venta.Total <= 0)
                return false;
            VentaRepository repository = new VentaRepository();
            repository.Crear(venta);
            return true;
        }

        public List<Venta> ObtenerVentas()
        {
            return _repository.ObtenerTodas();

        }
        public void ActualizarTotal(int ventaId, decimal total)
        {
            _repository.ActualizarTotal(ventaId, total);
        }

        public int CrearVentaYDevolverId(Venta venta)
        {
            if (venta == null)
                return 0;

            if (venta.ClienteId <= 0)
                return 0;

            if (venta.Fecha == default)
                venta.Fecha = DateTime.Now;

            venta.Total = 0;

            return _repository.CrearYDevolverId(venta);
        }

        public void RecalcularTotal(int ventaId)
        {
            var detalleRepo = new DetalleVentaRepository();
            var ventaRepo = new VentaRepository();

            decimal total = detalleRepo.CalcularTotalVenta(ventaId);

            ventaRepo.ActualizarTotal(ventaId, total);
        }


    }

}

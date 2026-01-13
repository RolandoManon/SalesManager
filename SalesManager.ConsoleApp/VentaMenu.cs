using SalesManager.Business;
using SalesManager.Entities;

namespace SalesManager.ConsoleApp
{
    public class VentaMenu
    {
        private readonly VentaService _ventaService;

        public VentaMenu()
        {
            _ventaService = new VentaService();
        }

        public void MostrarMenu()
        {
            int opcionVenta;

            do
            {
                Console.Clear();
                Console.WriteLine("======= Menú de Ventas =======\n");
                Console.WriteLine("1. Registrar nueva venta");
                Console.WriteLine("2. Ver ventas");
                Console.WriteLine("3. Volver al menú principal\n");

                if (!int.TryParse(Console.ReadLine(), out opcionVenta))
                {
                    Console.WriteLine("Debes escribir un número.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcionVenta)
                {
                    case 1:
                        CrearVenta();
                        break;

                    case 2:
                        ListarVentas();
                        break;

                    case 3:
                        Console.WriteLine("Volviendo al menú principal...");
                        Console.ReadKey();
                        break;

                    default:
                        Console.WriteLine("Opción no válida");
                        Console.ReadKey();
                        break;
                }

            } while (opcionVenta != 3);
        }

        private void CrearVenta()
        {
            Console.Write("Id del Cliente: ");
            if (!int.TryParse(Console.ReadLine(), out int clienteId))
            {
                Console.WriteLine("Id inválido");
                Console.ReadKey();
                return;
            }

            Venta venta = new Venta
            {
                ClienteId = clienteId,
                Fecha = DateTime.Now,
                Total = 0
            };

            int ventaId = _ventaService.CrearVentaYDevolverId(venta);

            Console.WriteLine($"Venta #{ventaId} creada.");
            Console.ReadKey();

            
            DetalleVentaMenu.MostrarMenu(ventaId);
        }

        private void ListarVentas()
        {
            var ventas = _ventaService.ObtenerVentas();

            if (ventas.Count == 0)
            {
                Console.WriteLine("No hay ventas registradas");
                Console.ReadKey();
                return;
            }

            foreach (var v in ventas)
            {
                Console.WriteLine(
                    $"Id: {v.Id} | Cliente: {v.NombreCliente} | Fecha: {v.Fecha} | Total: {v.Total}");
            }

            Console.ReadKey();
        }
    }
}

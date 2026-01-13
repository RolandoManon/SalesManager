using SalesManager.Business;
using SalesManager.Entities;

namespace SalesManager.ConsoleApp
{
    public static class DetalleVentaMenu
    {
        public static void MostrarMenu(int ventaId)
        {
            DetalleVentaService detalleService = new DetalleVentaService();

            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("======= Detalle de Venta =======");
                Console.WriteLine("1. Agregar producto");
                Console.WriteLine("2. Finalizar venta");
                Console.WriteLine("3. Cancelar\n");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opción inválida");
                    Console.ReadKey();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Id Producto: ");
                        if (!int.TryParse(Console.ReadLine(), out int productoId))
                        {
                            Console.WriteLine("Id inválido");
                            Console.ReadKey();
                            break;
                        }

                        Console.Write("Cantidad: ");
                        if (!int.TryParse(Console.ReadLine(), out int cantidad))
                        {
                            Console.WriteLine("Cantidad inválida");
                            Console.ReadKey();
                            break;
                        }

                        DetalleVenta detalle = new DetalleVenta
                        {
                            VentaId = ventaId,
                            ProductoId = productoId,
                            Cantidad = cantidad
                        };

                        bool creado = detalleService.CrearDetalle(detalle);

                        Console.WriteLine(creado
                            ? "Producto agregado correctamente"
                            : "No se pudo agregar el producto");

                        Console.ReadKey();
                        break;

                    case 2:
                        Console.WriteLine("Venta finalizada correctamente");
                        Console.ReadKey();
                        return;

                    case 3:
                        Console.WriteLine("Venta cancelada");
                        Console.ReadKey();
                        return;
                }

            } while (true);
        }

    }
}

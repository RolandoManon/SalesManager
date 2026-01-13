using SalesManager.Business;
using SalesManager.Business.SalesManager.Business;
using SalesManager.Entities;
using System;


namespace SalesManager.ConsoleApp
{
    public class ProductosMenu
    {
        public static void ProductoMenu()
        {
            int ProductoOption;
            ProductoService productoService = new ProductoService();
            do
            {
                Console.Clear();

                Console.WriteLine("======= Administrador de Productos =======\n");
                Console.WriteLine("¿Qué deseas hacer?");
                Console.WriteLine("1. Agregar Productos");
                Console.WriteLine("2. Ver Productos");
                Console.WriteLine("3. Actualizar Producto");
                Console.WriteLine("4. Eliminar Producto");
                Console.WriteLine("5. Volver\n");

                if (!int.TryParse(Console.ReadLine(), out ProductoOption))
                {
                    Console.WriteLine("Debes escribir un número.");
                    Console.ReadKey();
                    continue;
                }

                switch (ProductoOption)
                {
                    case 1:
                        
                        Producto producto = new Producto();

                        Console.Write("Nombre del producto: ");
                        producto.Nombre = Console.ReadLine();

                        Console.Write("Precio: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal precio))
                        {
                            Console.WriteLine("Precio inválido");
                            return;
                        }
                        producto.Precio = precio;

                        Console.Write("Stock: ");
                        if (!int.TryParse(Console.ReadLine(), out int stock))
                        {
                            Console.WriteLine("Stock inválido");
                            return;
                        }
                        producto.Stock = stock;

                        bool creado = productoService.CrearProducto(producto);

                        if (creado)
                            Console.WriteLine("Producto creado correctamente");
                        else
                            Console.WriteLine("No se pudo crear el producto");
                        Console.ReadKey();
                        break;


                    case 2:
                        ProductoService ProductoService = new ProductoService();
                        List<Producto> productos = ProductoService.ObtenerProductos();


                        if (productos.Count == 0)
                        {
                            Console.WriteLine("No hay clientes registrados.");
                        }
                        else
                        {
                            foreach (Producto p in productos)
                            {
                                Console.WriteLine($"Id: {p.Id}");
                                Console.WriteLine($"Nombre: {p.Nombre}");
                                Console.WriteLine($"Precio: {p.Precio}");
                                Console.WriteLine($"Stock: {p.Stock}");
                                Console.WriteLine("-----------------------");
                            }
                        }
                        Console.ReadKey();
                        break;

                    case 3: 
                        {
                            Console.Write("Ingrese el Id del Producto a actualizar: ");
                            if (!int.TryParse(Console.ReadLine(), out int idActualizar))
                            {
                                Console.WriteLine("Id inválido");
                                Console.ReadKey();
                                break;
                            }

                            Producto actualizarProducto = new Producto { Id = idActualizar };

                            Console.Write("Nuevo nombre: ");
                            actualizarProducto.Nombre = Console.ReadLine();

                            Console.Write("Nuevo precio: ");
                            if (!decimal.TryParse(Console.ReadLine(), out decimal Precio))
                            {
                                Console.WriteLine("Precio inválido");
                                Console.ReadKey();
                                break;
                            }
                            actualizarProducto.Precio = Precio;

                            Console.Write("Nuevo stock: ");
                            if (!int.TryParse(Console.ReadLine(), out int Stock))
                            {
                                Console.WriteLine("Stock inválido");
                                Console.ReadKey();
                                break;
                            }
                            actualizarProducto.Stock = Stock;

                            bool actualizado = productoService.ActualizarProducto(actualizarProducto);

                            Console.WriteLine(actualizado
                                ? "Producto actualizado correctamente"
                                : "No se pudo actualizar el Producto");

                            Console.ReadKey();
                            break;
                        }

                    case 4:
                        Console.WriteLine("Ingrese el ID del Producto que desea eliminar");
                        if (!int.TryParse(Console.ReadLine(), out int idEliminar))
                        {
                            Console.WriteLine("Id inválido");
                            Console.ReadKey();
                            break;
                        }
                        bool eliminado = productoService.EliminarProducto(idEliminar);
                        Console.WriteLine(eliminado
                            ? "Producto eliminado correctamente"
                            : "No se pudo eliminar el Producto");
                        break;

                    case 5:
                        Console.WriteLine("Volviendo al Menu principal......");
                        break;
                    default:
                        Console.WriteLine("Opción no válida");
                        Console.ReadKey();
                        break;
                }

            } while (ProductoOption != 5);
        }
    }
}

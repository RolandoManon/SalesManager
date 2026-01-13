using SalesManager.Business;
using SalesManager.Business.SalesManager.Business;
using SalesManager.ConsoleApp;
using SalesManager.Entities;
using System;


class Program
{
    static void Main()
    {
        
        int option;
        
        do
        {
            Console.Clear();

            Console.WriteLine("======= Bienvenido al Sales Manager =======\n");
            Console.WriteLine("¿Qué deseas hacer?");
            Console.WriteLine("1. Gestion de Clientes");
            Console.WriteLine("2. Gestion de Productos");
            Console.WriteLine("3. Ventas");
            Console.WriteLine("4. Salir\n");

            if (!int.TryParse(Console.ReadLine(), out option))
            {
                Console.WriteLine("Debes escribir un número.");
                Console.ReadKey();
                continue;
            }

            switch (option)
            {
                case 1:
                    {
                        MenuClientes.MenuCliente();
                        break;
                    }

                case 2:
                    {
                        ProductosMenu.ProductoMenu();
                        break;
                    }      

            

                case 3:
                    {
                        VentaMenu ventaMenu = new VentaMenu();
                        ventaMenu.MostrarMenu();
                        break;
                    }

                case 4:
                    {
                        Console.WriteLine("Saliendo del programa...");
                        Console.ReadKey();
                        break;
                    }

                default:
                    {
                        Console.WriteLine("Opción no válida");
                        Console.ReadKey();
                        break;
                    }
            }

        } while (option != 4);

       
    }
}

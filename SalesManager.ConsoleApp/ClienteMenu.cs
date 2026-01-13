using SalesManager.Business;
using SalesManager.Entities;
using System;
using System.Collections.Generic;

namespace SalesManager.ConsoleApp
{
    public static class MenuClientes
    {
        public static void MenuCliente()
        {
            int clienteOption;
            ClienteService clienteService = new ClienteService();

            do
            {
                Console.Clear();

                Console.WriteLine("======= Administrador de Clientes =======\n");
                Console.WriteLine("¿Qué deseas hacer?");
                Console.WriteLine("1. Agregar Clientes");
                Console.WriteLine("2. Ver Clientes");
                Console.WriteLine("3. Actualizar Cliente");
                Console.WriteLine("4. Eliminar Cliente");
                Console.WriteLine("5. Volver\n");

                if (!int.TryParse(Console.ReadLine(), out clienteOption))
                {
                    Console.WriteLine("Debes escribir un número.");
                    Console.ReadKey();
                    continue;
                }

                switch (clienteOption)
                {

                    case 1:
                        Cliente nuevoCliente = new Cliente();
                        Console.Write("Nombre del cliente: ");
                        nuevoCliente.Nombre = Console.ReadLine();
                        Console.Write("Email del cliente: ");
                        nuevoCliente.Email = Console.ReadLine();
                        Console.Write("Teléfono del cliente: ");
                        nuevoCliente.Telefono = Console.ReadLine();
                        bool creado = clienteService.CrearCliente(nuevoCliente);
                        Console.WriteLine(creado
                            ? "Cliente creado correctamente"
                            : "No se pudo crear el cliente");
                        Console.ReadKey();
                        break;



                    case 2:
                        List<Cliente> clientes = clienteService.ObtenerClientes();

                        if (clientes.Count == 0)
                        {
                            Console.WriteLine("No hay clientes registrados.");
                        }
                        else
                        {
                            foreach (Cliente c in clientes)
                            {
                                Console.WriteLine($"Id: {c.Id}");
                                Console.WriteLine($"Nombre: {c.Nombre}");
                                Console.WriteLine($"Email: {c.Email}");
                                Console.WriteLine($"Teléfono: {c.Telefono}");
                                Console.WriteLine("-----------------------");
                            }
                        }
                        Console.ReadKey();
                        break;

                    case 3:
                        Console.Write("Ingrese el Id del cliente a actualizar: ");
                        if (!int.TryParse(Console.ReadLine(), out int idActualizar))
                        {
                            Console.WriteLine("Id inválido");
                            Console.ReadKey();
                            break;
                        }

                        Cliente clienteActualizar = new Cliente { Id = idActualizar };

                        Console.Write("Nuevo nombre: ");
                        clienteActualizar.Nombre = Console.ReadLine();

                        Console.Write("Nuevo email: ");
                        clienteActualizar.Email = Console.ReadLine();

                        Console.Write("Nuevo teléfono: ");
                        clienteActualizar.Telefono = Console.ReadLine();

                        bool actualizado = clienteService.ActualizarCliente(clienteActualizar);
                        Console.WriteLine(actualizado
                            ? "Cliente actualizado correctamente"
                            : "No se pudo actualizar el cliente");

                        Console.ReadKey();
                        break;

                    case 4:
                        Console.Write("Ingrese el Id del cliente a eliminar: ");
                        if (!int.TryParse(Console.ReadLine(), out int idEliminar))
                        {
                            Console.WriteLine("Id inválido");
                            Console.ReadKey();
                            break;
                        }

                        bool eliminado = clienteService.EliminarCliente(idEliminar);
                        Console.WriteLine(eliminado
                            ? "Cliente eliminado correctamente"
                            : "No se pudo eliminar el cliente");

                        Console.ReadKey();
                        break;

                    case 5:
                        Console.WriteLine("Volviendo al Menu principal......");
                        break;

                    default:
                        Console.WriteLine("Opción no válida");
                        Console.ReadKey();
                        break;
                }

            } while (clienteOption != 5);
        }
    }
}

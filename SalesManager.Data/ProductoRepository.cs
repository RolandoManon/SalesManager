using SalesManager.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace SalesManager.Data
{
    public class ProductoRepository
    {
        private string connectionString =
           "Server=DESKTOP-A1TS4KN\\SQLEXPRESS;Database=SalesManagerDB;Trusted_Connection=True;TrustServerCertificate=True;";
        public void Crear(Producto producto)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string query = @"INSERT INTO Productos (Nombre, Precio, Stock)
                             VALUES (@Nombre, @Precio, @Stock)";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Nombre", producto.Nombre);
            command.Parameters.AddWithValue("@Precio", producto.Precio);
            command.Parameters.AddWithValue("@Stock", producto.Stock);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public List<Producto> ObtenerTodos()
        {
            List<Producto> productos = new List<Producto>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, Nombre, Precio, Stock FROM Productos";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Producto p = new Producto
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Precio = reader.GetDecimal(2),
                        Stock = reader.GetInt32(3)
                    };
                    productos.Add(p);
                }
            }
            return productos;
        }

        public void Actualizar(Producto producto)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            string query = @"UPDATE Productos
                     SET Nombre = @Nombre,
                         Precio = @Precio,
                         Stock = @Stock
                     WHERE Id = @Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", producto.Id);
            command.Parameters.AddWithValue("@Nombre", producto.Nombre);
            command.Parameters.AddWithValue("@Precio", producto.Precio);
            command.Parameters.AddWithValue("@Stock", producto.Stock);
            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string query = "DELETE FROM Productos WHERE Id = @Id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void RestarStock(int productoId, int cantidad)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string query = @"UPDATE Productos
                     SET Stock = Stock - @Cantidad
                     WHERE Id = @ProductoId";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Cantidad", cantidad);
            command.Parameters.AddWithValue("@ProductoId", productoId);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public int ObtenerStock(int productoId)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string query = "SELECT Stock FROM Productos WHERE Id = @Id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", productoId);

            connection.Open();

            object result = command.ExecuteScalar();

            if (result == null)
                return 0;

            return Convert.ToInt32(result);
        }

        public decimal ObtenerPrecio(int productoId)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string query = "SELECT Precio FROM Productos WHERE Id = @Id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", productoId);

            connection.Open();

            object result = command.ExecuteScalar();

            if (result == null || result == DBNull.Value)
                return 0;

            return Convert.ToDecimal(result);
        }


    }
}

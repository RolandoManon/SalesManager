using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using SalesManager.Entities;

namespace SalesManager.Data
{
    public class VentaRepository
    {
        private string connectionString =
           "Server=DESKTOP-A1TS4KN\\SQLEXPRESS;Database=SalesManagerDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public void Crear(Entities.Venta venta)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            string query = @"INSERT INTO Ventas (Fecha, ClienteId, Total)
                             VALUES (@Fecha, @ClienteId, @Total)";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Fecha", venta.Fecha);
            command.Parameters.AddWithValue("@ClienteId", venta.ClienteId);
            command.Parameters.AddWithValue("@Total", venta.Total);
            connection.Open();
            command.ExecuteNonQuery();
        }

        public List<Venta> ObtenerTodas()
        {
            List<Venta> ventas = new List<Venta>();

            using SqlConnection connection = new SqlConnection(connectionString);
            string query = @"
            SELECT v.Id, c.Nombre, v.Fecha, v.Total
            FROM Ventas v
            INNER JOIN Clientes c ON v.ClienteId = c.Id";

            SqlCommand command = new SqlCommand(query, connection);
            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ventas.Add(new Venta
                {
                    Id = reader.GetInt32(0),
                    NombreCliente = reader.GetString(1),
                    Fecha = reader.GetDateTime(2),
                    Total = reader.GetDecimal(3)
                });
            }

            return ventas;
        }
        public void ActualizarTotal(int ventaId, decimal total)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string query = "UPDATE Ventas SET Total = @Total WHERE Id = @Id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Total", total);
            command.Parameters.AddWithValue("@Id", ventaId);

            connection.Open();
            command.ExecuteNonQuery();
        }
        public int CrearYDevolverId(Venta venta)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string query = @"
                INSERT INTO Ventas (Fecha, ClienteId, Total)
                OUTPUT INSERTED.Id
                VALUES (@Fecha, @ClienteId, @Total)";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Fecha", venta.Fecha);
            command.Parameters.AddWithValue("@ClienteId", venta.ClienteId);
            command.Parameters.AddWithValue("@Total", venta.Total);

            connection.Open();
            return (int)command.ExecuteScalar();
        }

    }
}

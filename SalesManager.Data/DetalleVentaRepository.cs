using System;
using Microsoft.Data.SqlClient;
using SalesManager.Entities;


namespace SalesManager.Data
{
    public class DetalleVentaRepository
    {
        private string connectionString =
           "Server=DESKTOP-A1TS4KN\\SQLEXPRESS;Database=SalesManagerDB;Trusted_Connection=True;TrustServerCertificate=True;";
        public void Crear(DetalleVenta detalleVenta)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            string query = @"INSERT INTO DetalleVentas (VentaId, ProductoId, Cantidad, PrecioUnitario)
                             VALUES (@VentaId, @ProductoId, @Cantidad, @PrecioUnitario)";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@VentaId", detalleVenta.VentaId);
            command.Parameters.AddWithValue("@ProductoId", detalleVenta.ProductoId);
            command.Parameters.AddWithValue("@Cantidad", detalleVenta.Cantidad);
            command.Parameters.AddWithValue("@PrecioUnitario", detalleVenta.PrecioUnitario);
            connection.Open();
            command.ExecuteNonQuery();
        }
        public decimal CalcularTotalVenta(int ventaId)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string query = @"SELECT SUM(Cantidad * PrecioUnitario)
                     FROM DetalleVentas
                     WHERE VentaId = @VentaId";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@VentaId", ventaId);

            connection.Open();

            object result = command.ExecuteScalar();

            if (result == DBNull.Value)
                return 0;

            return Convert.ToDecimal(result);
        }
    }
}

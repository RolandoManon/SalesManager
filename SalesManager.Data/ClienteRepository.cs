using SalesManager.Entities;
using Microsoft.Data.SqlClient;

namespace SalesManager.Data
{
    public class ClienteRepository
    {
        private string connectionString =
           "Server=DESKTOP-A1TS4KN\\SQLEXPRESS;Database=SalesManagerDB;Trusted_Connection=True;TrustServerCertificate=True;";


        public void Crear(Cliente cliente)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string query = @"INSERT INTO Clientes (Nombre, Email, Telefono)
                             VALUES (@Nombre, @Email, @Telefono)";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Nombre", cliente.Nombre);
            command.Parameters.AddWithValue("@Email", cliente.Email);
            command.Parameters.AddWithValue("@Telefono", cliente.Telefono);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public List<Cliente> ObtenerTodos()
        {
            List<Cliente> cliente = new List<Cliente>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, Nombre,Telefono, Email FROM Clientes";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Cliente c = new Cliente
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Email = reader.GetString(2),
                        Telefono = reader.GetString(3)
                    };
                    cliente.Add(c);
                }

            }

            return cliente;
        }

        public void Actualizar(Cliente cliente)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string query = @"UPDATE Clientes
                     SET Nombre = @Nombre,
                         Email = @Email,
                         Telefono = @Telefono
                     WHERE Id = @Id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", cliente.Id);
            command.Parameters.AddWithValue("@Nombre", cliente.Nombre);
            command.Parameters.AddWithValue("@Email", cliente.Email);
            command.Parameters.AddWithValue("@Telefono", cliente.Telefono);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string query = "DELETE FROM Clientes WHERE Id = @Id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            connection.Open();
            command.ExecuteNonQuery();
        }
    }
}

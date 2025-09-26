using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace CRUDCLIENTES
{
    public class ClienteDAL
    {
        // Cambia esta cadena de conexión según tu configuración
        private readonly string connectionString = @"Server=LAB1502-024\SQLEXPRESS;Database=Neptuno;User Id=userHugo;Password=user;";

        // Obtener solo clientes activos (Activo = 1)
        public List<Cliente> ObtenerClientesActivos()
        {
            var listaClientes = new List<Cliente>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM Clientes WHERE Activo = 1";

                SqlCommand cmd = new SqlCommand(sql, conn);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Cliente c = new Cliente
                        {
                            IdCliente = reader["IdCliente"].ToString(),
                            NombreCompañia = reader["NombreCompañia"].ToString(),
                            NombreContacto = reader["NombreContacto"]?.ToString() ?? "",
                            CargoContacto = reader["CargoContacto"]?.ToString() ?? "",
                            Direccion = reader["Direccion"]?.ToString() ?? "",
                            Ciudad = reader["Ciudad"]?.ToString() ?? "",
                            Region = reader["Region"]?.ToString() ?? "",
                            CodPostal = reader["CodPostal"]?.ToString() ?? "",
                            Pais = reader["Pais"]?.ToString() ?? "",
                            Telefono = reader["Telefono"]?.ToString() ?? "",
                            Fax = reader["Fax"]?.ToString() ?? ""
                        };
                        listaClientes.Add(c);
                    }
                }
            }

            return listaClientes;
        }

        // Obtener un cliente por ID (activo o no)
        public Cliente ObtenerClientePorId(string idCliente)
        {
            Cliente cliente = null;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM Clientes WHERE IdCliente = @IdCliente";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@IdCliente", idCliente);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        cliente = new Cliente
                        {
                            IdCliente = reader["IdCliente"].ToString(),
                            NombreCompañia = reader["NombreCompañia"].ToString(),
                            NombreContacto = reader["NombreContacto"]?.ToString() ?? "",
                            CargoContacto = reader["CargoContacto"]?.ToString() ?? "",
                            Direccion = reader["Direccion"]?.ToString() ?? "",
                            Ciudad = reader["Ciudad"]?.ToString() ?? "",
                            Region = reader["Region"]?.ToString() ?? "",
                            CodPostal = reader["CodPostal"]?.ToString() ?? "",
                            Pais = reader["Pais"]?.ToString() ?? "",
                            Telefono = reader["Telefono"]?.ToString() ?? "",
                            Fax = reader["Fax"]?.ToString() ?? ""
                        };
                    }
                }
            }

            return cliente;
        }

        // Agregar nuevo cliente (Activo por defecto = 1)
        public bool AgregarCliente(Cliente cliente)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"INSERT INTO Clientes
                               (IdCliente, NombreCompañia, NombreContacto, CargoContacto, Direccion, Ciudad, Region, CodPostal, Pais, Telefono, Fax, Activo)
                               VALUES (@IdCliente, @NombreCompañia, @NombreContacto, @CargoContacto, @Direccion, @Ciudad, @Region, @CodPostal, @Pais, @Telefono, @Fax, 1)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@IdCliente", cliente.IdCliente);
                cmd.Parameters.AddWithValue("@NombreCompañia", cliente.NombreCompañia);
                cmd.Parameters.AddWithValue("@NombreContacto", cliente.NombreContacto ?? "");
                cmd.Parameters.AddWithValue("@CargoContacto", cliente.CargoContacto ?? "");
                cmd.Parameters.AddWithValue("@Direccion", cliente.Direccion ?? "");
                cmd.Parameters.AddWithValue("@Ciudad", cliente.Ciudad ?? "");
                cmd.Parameters.AddWithValue("@Region", cliente.Region ?? "");
                cmd.Parameters.AddWithValue("@CodPostal", cliente.CodPostal ?? "");
                cmd.Parameters.AddWithValue("@Pais", cliente.Pais ?? "");
                cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono ?? "");
                cmd.Parameters.AddWithValue("@Fax", cliente.Fax ?? "");

                conn.Open();
                int filas = cmd.ExecuteNonQuery();

                return filas > 0;
            }
        }

        // Actualizar cliente (no cambia Activo)
        public bool ActualizarCliente(Cliente cliente)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"UPDATE Clientes SET
                               NombreCompañia = @NombreCompañia,
                               NombreContacto = @NombreContacto,
                               CargoContacto = @CargoContacto,
                               Direccion = @Direccion,
                               Ciudad = @Ciudad,
                               Region = @Region,
                               CodPostal = @CodPostal,
                               Pais = @Pais,
                               Telefono = @Telefono,
                               Fax = @Fax
                               WHERE IdCliente = @IdCliente";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@IdCliente", cliente.IdCliente);
                cmd.Parameters.AddWithValue("@NombreCompañia", cliente.NombreCompañia);
                cmd.Parameters.AddWithValue("@NombreContacto", cliente.NombreContacto ?? "");
                cmd.Parameters.AddWithValue("@CargoContacto", cliente.CargoContacto ?? "");
                cmd.Parameters.AddWithValue("@Direccion", cliente.Direccion ?? "");
                cmd.Parameters.AddWithValue("@Ciudad", cliente.Ciudad ?? "");
                cmd.Parameters.AddWithValue("@Region", cliente.Region ?? "");
                cmd.Parameters.AddWithValue("@CodPostal", cliente.CodPostal ?? "");
                cmd.Parameters.AddWithValue("@Pais", cliente.Pais ?? "");
                cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono ?? "");
                cmd.Parameters.AddWithValue("@Fax", cliente.Fax ?? "");

                conn.Open();
                int filas = cmd.ExecuteNonQuery();

                return filas > 0;
            }
        }

        // Eliminación lógica (Activo = 0)
        public bool EliminarCliente(string idCliente, out string mensaje)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "UPDATE Clientes SET Activo = 0 WHERE IdCliente = @IdCliente";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@IdCliente", idCliente);

                try
                {
                    conn.Open();
                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        mensaje = "Cliente eliminado correctamente (lógicamente).";
                        return true;
                    }
                    else
                    {
                        mensaje = "No se encontró el cliente para eliminar.";
                        return false;
                    }
                }
                catch (SqlException ex)
                {
                    mensaje = $"Error SQL: {ex.Message}";
                    return false;
                }
                catch (Exception ex)
                {
                    mensaje = $"Error: {ex.Message}";
                    return false;
                }
            }
        }

        // Buscar clientes activos por término en ID o NombreCompañia
        public List<Cliente> BuscarClientes(string termino)
        {
            var listaClientes = new List<Cliente>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT * FROM Clientes
                               WHERE Activo = 1 AND
                               (IdCliente LIKE @Termino OR NombreCompañia LIKE @Termino)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Termino", $"%{termino}%");

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Cliente c = new Cliente
                        {
                            IdCliente = reader["IdCliente"].ToString(),
                            NombreCompañia = reader["NombreCompañia"].ToString(),
                            NombreContacto = reader["NombreContacto"]?.ToString() ?? "",
                            CargoContacto = reader["CargoContacto"]?.ToString() ?? "",
                            Direccion = reader["Direccion"]?.ToString() ?? "",
                            Ciudad = reader["Ciudad"]?.ToString() ?? "",
                            Region = reader["Region"]?.ToString() ?? "",
                            CodPostal = reader["CodPostal"]?.ToString() ?? "",
                            Pais = reader["Pais"]?.ToString() ?? "",
                            Telefono = reader["Telefono"]?.ToString() ?? "",
                            Fax = reader["Fax"]?.ToString() ?? ""
                        };
                        listaClientes.Add(c);
                    }
                }
            }

            return listaClientes;
        }
    }
}

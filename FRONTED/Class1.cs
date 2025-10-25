using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using Transacciones.FRONTED;

namespace Transacciones.FRONTED
{
    internal class Class1
    {
        private string connectionString = "Server=localhost;Database=tienda;Uid=root;Pwd=root;";

        // Obtener la conexión
        private MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        // Obtener los productos
        public DataTable GetProductos()
        {
            DataTable productos = new DataTable();

            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM productos";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        adapter.Fill(productos);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener los productos: {ex.Message}");
            }

            return productos;
        }

        // Marcar producto como descontinuado
        public void DescontinuarProducto(int idProducto)
        {
            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();
                    string query = "UPDATE productos SET descontinuado = true WHERE idProducto = @idProducto";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@idProducto", idProducto);
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            MessageBox.Show("Producto descontinuado correctamente.");
                        else
                            MessageBox.Show("No se encontró el producto.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al descontinuar el producto: {ex.Message}");
            }
        }
    }
}

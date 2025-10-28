using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transacciones.MODELS;

namespace Transacciones.BACKEND
{
    internal class ProductoDao
    {
        public Producto? ObtenerPorCodigo(string codigoBarras)
        {
            Producto? producto = null;

            using (MySqlConnection conn = ConnectionDao.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM productos WHERE codigoBarras = @codigo;";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@codigo", codigoBarras);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            producto = new Producto
                            {
                                IdProducto = Convert.ToInt32(reader["idProducto"]),
                                Nombre = reader["nombre"].ToString(),
                                Marca = reader["marca"].ToString(),
                                CodigoBarras = reader["codigoBarras"].ToString(),
                                UnidadesStock = Convert.ToInt32(reader["UnidadesStock"]),
                                PrecioUnitario = Convert.ToDecimal(reader["precioUnitario"]),
                                IdProveedor = reader["idProvedor"] == DBNull.Value ? null : Convert.ToInt32(reader["idProvedor"]),
                                CantidadPorPieza = reader["cantidadPorPieza"].ToString(),
                                Descontinuado = Convert.ToBoolean(reader["descontinuado"])
                            };
                        }
                    }
                }
            }

            return producto;
        }

        public bool DescontinuarProductos(List<Producto> productos)
        {
            using (var conn = ConnectionDao.GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        string sql = "UPDATE productos SET descontinuado = TRUE WHERE idProducto = @id;";
                        using (var cmd = new MySqlCommand(sql, conn, trans))
                        {
                            foreach (var p in productos)
                            {
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@id", p.IdProducto);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        Console.WriteLine("Error al descontinuar: " + ex.Message);
                        return false;
                    }
                }
            }
        }
    }
}

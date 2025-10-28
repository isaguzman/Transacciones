using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Transacciones.BACKEND;
using Transacciones.MODELS;

namespace Transacciones
{
    public partial class Form2 : Form
    {
        private readonly ProductoDao productoDao = new ProductoDao();
        private DataTable tablaProductos;

        public Form2()
        {
            InitializeComponent();
            InicializarGrid();
        }

        private void InicializarGrid()
        {
            tablaProductos = new DataTable();
            tablaProductos.Columns.Add("IdProducto", typeof(int));
            tablaProductos.Columns.Add("Nombre", typeof(string));
            tablaProductos.Columns.Add("Marca", typeof(string));
            tablaProductos.Columns.Add("CodigoBarras", typeof(string));
            tablaProductos.Columns.Add("UnidadesStock", typeof(int));
            tablaProductos.Columns.Add("PrecioUnitario", typeof(decimal));
            tablaProductos.Columns.Add("IdProveedor", typeof(int));
            tablaProductos.Columns.Add("CantidadPorPieza", typeof(string));
            tablaProductos.Columns.Add("Descontinuado", typeof(bool));

            dgvProductos.DataSource = tablaProductos;
            dgvProductos.Columns["IdProducto"].Visible = false; // opcional
        }

        private void btnDescontinuar_Click(object sender, EventArgs e)
        {
            if (tablaProductos.Rows.Count == 0)
            {
                MessageBox.Show("No hay productos para descontinuar.");
                return;
            }

            List<Producto> lista = new List<Producto>();
            foreach (DataRow fila in tablaProductos.Rows)
            {
                Producto p = new Producto
                {
                    IdProducto = Convert.ToInt32(fila["IdProducto"]),
                    CodigoBarras = fila["CodigoBarras"].ToString(),
                    Nombre = fila["Nombre"].ToString(),
                    PrecioUnitario = Convert.ToDecimal(fila["PrecioUnitario"])
                };
                lista.Add(p);
            }

            bool ok = productoDao.DescontinuarProductos(lista);

            if (ok)
            {
                MessageBox.Show("Productos descontinuados correctamente.");
                tablaProductos.Clear();
            }
            else
            {
                MessageBox.Show("Ocurrió un error al descontinuar los productos.");
            }
        }


        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buscarProducto()
        {
            string codigo = txtCodigo.Text.Trim();
            if (string.IsNullOrEmpty(codigo))
            {
                MessageBox.Show("Ingrese o escanee un código de barras.");
                return;
            }

            Producto? p = productoDao.ObtenerPorCodigo(codigo);
            if (p == null)
            {
                MessageBox.Show("Producto no encontrado.");
                return;
            }

            if (p.Descontinuado)
            {
                MessageBox.Show("Este producto ya está descontinuado y no puede agregarse.");
                return;
            }

            // En caso de que ya este
            var filas = tablaProductos.Select($"CodigoBarras = '{p.CodigoBarras.Replace("'", "''")}'");
            if (filas.Length > 0)
            {
                MessageBox.Show("El producto ya está en la lista.");
                return;
            }

            // Agregar
            DataRow fila = tablaProductos.NewRow();
            fila["IdProducto"] = p.IdProducto;
            fila["Nombre"] = p.Nombre;
            fila["Marca"] = p.Marca ?? "";
            fila["CodigoBarras"] = p.CodigoBarras;
            fila["UnidadesStock"] = p.UnidadesStock;
            fila["PrecioUnitario"] = p.PrecioUnitario;
            fila["IdProveedor"] = p.IdProveedor ?? 0;
            fila["CantidadPorPieza"] = p.CantidadPorPieza;
            fila["Descontinuado"] = p.Descontinuado;

            tablaProductos.Rows.Add(fila);

            txtCodigo.Clear();
            txtCodigo.Focus();
        }


        private void btnAgregar_Click(object sender, EventArgs e)
        {
            buscarProducto();
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCodigo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                buscarProducto();
            }
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}

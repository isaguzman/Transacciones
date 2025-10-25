using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Transacciones.FRONTED;

namespace Transacciones
{
    public partial class Form2 : Form
    {
        Class1 conexionBD = new Class1();
        public Form2()
        {
            InitializeComponent();
            CargarProductos();
        }
        private void CargarProductos()
        {
            dataGridView1.DataSource = conexionBD.GetProductos();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void btnDescontinuar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Obtener el ID del producto de la fila seleccionada
                int idProducto = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["idProducto"].Value);

                // Llamar al método para descontinuar el producto
                conexionBD.DescontinuarProducto(idProducto);

                // Volver a cargar la tabla para ver el cambio
                CargarProductos();
            }
            else
            {
                MessageBox.Show("Por favor selecciona un producto para descontinuar.");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

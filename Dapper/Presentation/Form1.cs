using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dapper.Presentation
{
    public partial class ftm_Productos : Form
    {
        ProductoRepository repo = new ProductoRepository();
        int idSeleccionado = 0;
        public ftm_Productos()
        {
            InitializeComponent();
        }
        private void CargarDatos()
        {
            try
            {
                dataGridView1.DataSource = repo.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ftm_Productos_Load(object sender, EventArgs e)
        {

        }

        private void btn_Agregar_Click(object sender, EventArgs e)
        {
            decimal precio;
            int stock;

            if (!decimal.TryParse(txt_Precio.Text, out precio) ||
                !int.TryParse(txt_Stock.Text, out stock))
            {
                MessageBox.Show("Datos inválidos");
                return;
            }

            Producto p = new Producto()
            {
                Nombre = txt_Nombre.Text,
                Precio = precio,
                Stock = stock
            };

            repo.Insertar(p);
            CargarDatos();
        }

        private void btn_Actualizar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un producto primero");
                return;
            }

            decimal precio;
            int stock;

            if (!decimal.TryParse(txt_Precio.Text, out precio) ||
                !int.TryParse(txt_Stock.Text, out stock))
            {
                MessageBox.Show("Datos inválidos");
                return;
            }

            Producto p = new Producto()
            {
                Id = idSeleccionado,
                Nombre = txt_Nombre.Text,
                Precio = precio,
                Stock = stock
            };

            repo.Actualizar(p);
            CargarDatos();
        }


        private void btn_Eliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un producto primero");
                return;
            }

            var confirm = MessageBox.Show("¿Seguro que deseas eliminar?", "Confirmar", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                repo.Eliminar(idSeleccionado);
                CargarDatos();
                idSeleccionado = 0;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dataGridView1.Rows[e.RowIndex];

                if (fila.Cells["Id"].Value != null)
                    idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);

                txt_Nombre.Text = fila.Cells["Nombre"].Value?.ToString();
                txt_Precio.Text = fila.Cells["Precio"].Value?.ToString();
                txt_Stock.Text = fila.Cells["Stock"].Value?.ToString();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dataGridView1.Rows[e.RowIndex];

                idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
                txt_Nombre.Text = fila.Cells["Nombre"].Value.ToString();
                txt_Precio.Text = fila.Cells["Precio"].Value.ToString();
                txt_Stock.Text = fila.Cells["Stock"].Value.ToString();
            }
        }

        private void btn_Listar_Click(object sender, EventArgs e)
        {
            CargarDatos();
            MessageBox.Show("Datos actualizados");
        }
    }
    
}

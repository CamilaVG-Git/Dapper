using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dapper;

namespace Dapper2._0
{
    public partial class frm_Formulario : Form
    {
        ProductoRepository repo = new ProductoRepository();
        int idSeleccionado = 0;
        public frm_Formulario()
        {
            InitializeComponent();
        }
        private void CargarDatos()
        {
            dataGridView1.DataSource = repo.Listar();
        }

        private void frm_Formulario_Load(object sender, EventArgs e)
        {

        }

        private void btn_Agregar_Click(object sender, EventArgs e)
        {
            decimal precio;
            int stock;

            if (!decimal.TryParse(txt_Precio.Text, out precio) ||
                !int.TryParse(txt_Stock.Text, out stock))
            {
                MessageBox.Show("Precio o Stock inválidos");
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
            LimpiarCampos();
        }

        private void btn_Actualizar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un registro primero");
                return;
            }

            decimal precio;
            int stock;

            if (!decimal.TryParse(txt_Precio.Text, out precio) ||
                !int.TryParse(txt_Stock.Text, out stock))
            {
                MessageBox.Show("Precio o Stock inválidos");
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
            LimpiarCampos();
        }

        private void btn_Eliminar_Click(object sender, EventArgs e)
        {
            {
                if (idSeleccionado == 0)
                {
                    MessageBox.Show("Selecciona un registro primero");
                    return;
                }

                repo.Eliminar(idSeleccionado);
                CargarDatos();
                LimpiarCampos();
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
        }
        private void LimpiarCampos()
        {
            txt_Nombre.Clear();
            txt_Precio.Clear();
            txt_Stock.Clear();
            idSeleccionado = 0;
        }
    }
}

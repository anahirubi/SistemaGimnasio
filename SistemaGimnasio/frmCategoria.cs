using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidad;
using CapaLogica;

namespace SistemaGimnasio
{
    public partial class frmCategoria : Form
    {
        public frmCategoria()
        {
            InitializeComponent();
            ListarCategoria();
        }

        // LISTAR CATEGORIAS
        private void ListarCategoria()
        {
            dgvCategoria.DataSource = null;
            dgvCategoria.DataSource = logCategoria.Instancia.ListarCategoria();

            dgvCategoria.Columns["CategoriaID"].HeaderText = "ID";
            dgvCategoria.Columns["Codigo"].HeaderText = "Código";
            dgvCategoria.Columns["Nombre"].HeaderText = "Nombre";
            dgvCategoria.Columns["Descripcion"].HeaderText = "Descripción";
            dgvCategoria.Columns["Estado"].HeaderText = "Estado";

            dgvCategoria.Columns["Estado"].Visible = false;
        }
        private void Limpiar()
        {
            txtCategoriaID.Clear();
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();

            txtCategoriaID.ReadOnly = true;
            txtCodigo.Focus();
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el código y el nombre de la categoría.");
                return;
            }

            try
            {
                entCategoria cat = new entCategoria();

                cat.Codigo = txtCodigo.Text.Trim();
                cat.Nombre = txtNombre.Text.Trim();
                cat.Descripcion = txtDescripcion.Text.Trim();

                logCategoria.Instancia.InsertarCategoria(cat);

                MessageBox.Show("Categoría registrada correctamente.");

                ListarCategoria();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la categoría: " + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoriaID.Text))
            {
                MessageBox.Show("Seleccione una categoría de la tabla.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el código y el nombre de la categoría.");
                return;
            }

            try
            {
                entCategoria cat = new entCategoria();

                cat.CategoriaID = Convert.ToInt32(txtCategoriaID.Text);
                cat.Codigo = txtCodigo.Text.Trim();
                cat.Nombre = txtNombre.Text.Trim();
                cat.Descripcion = txtDescripcion.Text.Trim();

                logCategoria.Instancia.EditarCategoria(cat);

                MessageBox.Show("Categoría actualizada correctamente.");

                ListarCategoria();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar la categoría: " + ex.Message);
            }
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoriaID.Text))
            {
                MessageBox.Show("Seleccione una categoría de la tabla.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de desactivar esta categoría?",
                "Confirmar desactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    entCategoria cat = new entCategoria();

                    cat.CategoriaID = Convert.ToInt32(txtCategoriaID.Text);

                    logCategoria.Instancia.DesactivarCategoria(cat);

                    MessageBox.Show("Categoría desactivada correctamente.");

                    ListarCategoria();
                    Limpiar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al desactivar la categoría: " + ex.Message);
                }
            }
        }

        private void dgvCategoria_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvCategoria.Rows[e.RowIndex];

                txtCategoriaID.Text = fila.Cells["CategoriaID"].Value.ToString();
                txtCodigo.Text = fila.Cells["Codigo"].Value?.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value?.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value?.ToString();
            }
        }
    }
}

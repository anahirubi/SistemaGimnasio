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
    public partial class frmZona : Form
    {
        public frmZona()
        {
            InitializeComponent();
            ListarZona();
        }

        // LISTAR ZONAS
        private void ListarZona()
        {
            dgvZona.DataSource = null;
            dgvZona.DataSource = logZona.Instancia.ListarZona();

            dgvZona.Columns["ZonaID"].HeaderText = "ID";
            dgvZona.Columns["Codigo"].HeaderText = "Código";
            dgvZona.Columns["Nombre"].HeaderText = "Nombre";
            dgvZona.Columns["Descripcion"].HeaderText = "Descripción";
            dgvZona.Columns["Estado"].HeaderText = "Estado";

            dgvZona.Columns["Estado"].Visible = false;
        }

        // LIMPIAR CAMPOS
        private void Limpiar()
        {
            txtZonaID.Clear();
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();

            txtZonaID.ReadOnly = true;
            txtCodigo.Focus();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
    string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el código y el nombre de la zona.");
                return;
            }

            try
            {
                entZona zona = new entZona();

                zona.Codigo = txtCodigo.Text.Trim();
                zona.Nombre = txtNombre.Text.Trim();
                zona.Descripcion = txtDescripcion.Text.Trim();

                logZona.Instancia.InsertarZona(zona);

                MessageBox.Show("Zona registrada correctamente.");

                ListarZona();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la zona: " + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtZonaID.Text))
            {
                MessageBox.Show("Seleccione una zona de la tabla.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el código y el nombre de la zona.");
                return;
            }

            try
            {
                entZona zona = new entZona();

                zona.ZonaID = Convert.ToInt32(txtZonaID.Text);
                zona.Codigo = txtCodigo.Text.Trim();
                zona.Nombre = txtNombre.Text.Trim();
                zona.Descripcion = txtDescripcion.Text.Trim();

                logZona.Instancia.EditarZona(zona);

                MessageBox.Show("Zona actualizada correctamente.");

                ListarZona();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar la zona: " + ex.Message);
            }
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtZonaID.Text))
            {
                MessageBox.Show("Seleccione una zona de la tabla.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de desactivar esta zona?",
                "Confirmar desactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    entZona zona = new entZona();

                    zona.ZonaID = Convert.ToInt32(txtZonaID.Text);

                    logZona.Instancia.DesactivarZona(zona);

                    MessageBox.Show("Zona desactivada correctamente.");

                    ListarZona();
                    Limpiar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al desactivar la zona: " + ex.Message);
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dgvZona_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvZona.Rows[e.RowIndex];

                txtZonaID.Text = fila.Cells["ZonaID"].Value?.ToString();
                txtCodigo.Text = fila.Cells["Codigo"].Value?.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value?.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value?.ToString();
            }
        }
    }
}

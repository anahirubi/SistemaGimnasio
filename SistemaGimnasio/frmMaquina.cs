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
    public partial class frmMaquina : Form
    {
        public frmMaquina()
        {
            InitializeComponent();
            CargarCategorias();
            CargarZonas();
        }

        // LISTAR MAQUINAS
        private void ListarMaquina()
        {
            dgvMaquina.DataSource = null;
            dgvMaquina.DataSource = logMaquina.Instancia.ListarMaquina();

            dgvMaquina.Columns["MaquinaID"].HeaderText = "ID";
            dgvMaquina.Columns["CategoriaID"].Visible = false;
            dgvMaquina.Columns["NombreCategoria"].HeaderText = "Categoría";
            dgvMaquina.Columns["Nombre"].HeaderText = "Nombre";
            dgvMaquina.Columns["ZonaID"].Visible = false;
            dgvMaquina.Columns["NombreZona"].HeaderText = "Zona";
            dgvMaquina.Columns["Marca"].HeaderText = "Marca";
            dgvMaquina.Columns["Modelo"].HeaderText = "Modelo";
            dgvMaquina.Columns["FechaAdquision"].HeaderText = "Fecha de adquisición";
            dgvMaquina.Columns["Codigo"].HeaderText = "Código";
            dgvMaquina.Columns["Estado"].Visible = false;
        }

        // CARGAR CATEGORIAS
        private void CargarCategorias()
        {
            cboCategoria.DataSource = logCategoria.Instancia.ListarCategoria();
            cboCategoria.DisplayMember = "Nombre";
            cboCategoria.ValueMember = "CategoriaID";
        }

        // CARGAR ZONAS
        private void CargarZonas()
        {
            cboZona.DataSource = logZona.Instancia.ListarZona();
            cboZona.DisplayMember = "Nombre";
            cboZona.ValueMember = "ZonaID";
        }

        // LIMPIAR CAMPOS
        private void Limpiar()
        {
            txtMaquinaID.Clear();
            txtNombre.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            txtCodigo.Clear();

            txtMaquinaID.ReadOnly = true;

            if (cboCategoria.Items.Count > 0)
                cboCategoria.SelectedIndex = 0;

            if (cboZona.Items.Count > 0)
                cboZona.SelectedIndex = 0;

            dtpFechaAdquisicion.Value = DateTime.Today;

            txtNombre.Focus();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
    string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Ingrese el nombre y el código de la máquina.");
                return;
            }

            if (cboCategoria.SelectedValue == null || cboZona.SelectedValue == null)
            {
                MessageBox.Show("Seleccione una categoría y una zona.");
                return;
            }

            try
            {
                entMaquina maq = new entMaquina();

                maq.CategoriaID = Convert.ToInt32(cboCategoria.SelectedValue);
                maq.Nombre = txtNombre.Text.Trim();
                maq.ZonaID = Convert.ToInt32(cboZona.SelectedValue);
                maq.Marca = txtMarca.Text.Trim();
                maq.Modelo = txtModelo.Text.Trim();
                maq.FechaAdquision = dtpFechaAdquisicion.Value.Date;
                maq.Codigo = txtCodigo.Text.Trim();

                logMaquina.Instancia.InsertarMaquina(maq);

                MessageBox.Show("Máquina registrada correctamente.");

                ListarMaquina();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la máquina: " + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaquinaID.Text))
            {
                MessageBox.Show("Seleccione una máquina de la tabla.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Ingrese el nombre y el código de la máquina.");
                return;
            }

            if (cboCategoria.SelectedValue == null || cboZona.SelectedValue == null)
            {
                MessageBox.Show("Seleccione una categoría y una zona.");
                return;
            }

            try
            {
                entMaquina maq = new entMaquina();

                maq.MaquinaID = Convert.ToInt32(txtMaquinaID.Text);
                maq.CategoriaID = Convert.ToInt32(cboCategoria.SelectedValue);
                maq.Nombre = txtNombre.Text.Trim();
                maq.ZonaID = Convert.ToInt32(cboZona.SelectedValue);
                maq.Marca = txtMarca.Text.Trim();
                maq.Modelo = txtModelo.Text.Trim();
                maq.FechaAdquision = dtpFechaAdquisicion.Value.Date;
                maq.Codigo = txtCodigo.Text.Trim();

                logMaquina.Instancia.EditarMaquina(maq);

                MessageBox.Show("Máquina actualizada correctamente.");

                ListarMaquina();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar la máquina: " + ex.Message);
            }
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaquinaID.Text))
            {
                MessageBox.Show("Seleccione una máquina de la tabla.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de desactivar esta máquina?",
                "Confirmar desactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    entMaquina maq = new entMaquina();

                    maq.MaquinaID = Convert.ToInt32(txtMaquinaID.Text);

                    logMaquina.Instancia.DesactivarMaquina(maq);

                    MessageBox.Show("Máquina desactivada correctamente.");

                    ListarMaquina();
                    Limpiar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al desactivar la máquina: " + ex.Message);
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dgvMaquina_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvMaquina.Rows[e.RowIndex];

                txtMaquinaID.Text = fila.Cells["MaquinaID"].Value?.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value?.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value?.ToString();
                txtModelo.Text = fila.Cells["Modelo"].Value?.ToString();
                txtCodigo.Text = fila.Cells["Codigo"].Value?.ToString();

                cboCategoria.SelectedValue = Convert.ToInt32(fila.Cells["CategoriaID"].Value);
                cboZona.SelectedValue = Convert.ToInt32(fila.Cells["ZonaID"].Value);

                if (fila.Cells["FechaAdquision"].Value != DBNull.Value)
                {
                    dtpFechaAdquisicion.Value =
                        Convert.ToDateTime(fila.Cells["FechaAdquision"].Value);
                }
            }
        }
    }
}


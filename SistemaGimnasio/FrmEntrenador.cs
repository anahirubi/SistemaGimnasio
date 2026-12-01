using CapaEntidad;
using CapaLogica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGimnasio
{
    public partial class FrmEntrenador : Form
    {
        private LogEntrenador logEntrenador = new LogEntrenador();
        private LogTipoDocumento logTipoDocumento = new LogTipoDocumento();
        private LogEspecialidad logEspecialidad = new LogEspecialidad();

        public FrmEntrenador()
        {
            InitializeComponent();

            cmbTipoDocumento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEspecialidad.DropDownStyle = ComboBoxStyle.DropDownList;

            CargarTiposDocumento();
            CargarEspecialidades();
            ListarEntrenadores();

            btnRegistrar.Click += btnRegistrar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnDeshabilitar.Click += btnDeshabilitar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            dgvEntrenadores.CellClick += dgvEntrenadores_CellClick;
        }

        // CARGAR TIPOS DE DOCUMENTO
        private void CargarTiposDocumento()
        {
            cmbTipoDocumento.DataSource = logTipoDocumento.Listar();
            cmbTipoDocumento.DisplayMember = "Nombre";
            cmbTipoDocumento.ValueMember = "TipoDocumentoID";
        }

        // CARGAR ESPECIALIDADES
        private void CargarEspecialidades()
        {
            cmbEspecialidad.DataSource = logEspecialidad.Listar();
            cmbEspecialidad.DisplayMember = "Nombre";
            cmbEspecialidad.ValueMember = "EspecialidadID";
        }

        // LISTAR ENTRENADORES
        private void ListarEntrenadores()
        {
            dgvEntrenadores.DataSource = logEntrenador.Listar();
            dgvEntrenadores.ClearSelection();
        }

        // REGISTRAR ENTRENADOR
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "" ||
                txtNumeroDocumento.Text.Trim() == "" ||
                cmbTipoDocumento.SelectedValue == null ||
                cmbEspecialidad.SelectedValue == null)
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            try
            {
                Entrenador entrenador = new Entrenador();

                entrenador.Nombre_completo = txtNombre.Text.Trim();
                entrenador.Numero_documento = txtNumeroDocumento.Text.Trim();
                entrenador.TipoDocumentoID =
                    Convert.ToInt32(cmbTipoDocumento.SelectedValue);
                entrenador.EspecialidadID =
                    Convert.ToInt32(cmbEspecialidad.SelectedValue);

                logEntrenador.Registrar(entrenador);

                MessageBox.Show("Entrenador registrado correctamente.");

                ListarEntrenadores();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar entrenador: " + ex.Message);
            }
        }

        // SELECCIONAR ENTRENADOR DE LA TABLA
        private void dgvEntrenadores_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvEntrenadores.Rows[e.RowIndex];

                txtNombre.Text =
                    fila.Cells["Nombre_completo"].Value.ToString();

                txtNumeroDocumento.Text =
                    fila.Cells["Numero_documento"].Value.ToString();

                cmbTipoDocumento.SelectedValue =
                    Convert.ToInt32(fila.Cells["TipoDocumentoID"].Value);

                cmbEspecialidad.SelectedValue =
                    Convert.ToInt32(fila.Cells["EspecialidadID"].Value);
            }
        }

        // ACTUALIZAR ENTRENADOR
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvEntrenadores.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un entrenador.");
                return;
            }

            if (txtNombre.Text.Trim() == "" ||
                txtNumeroDocumento.Text.Trim() == "" ||
                cmbTipoDocumento.SelectedValue == null ||
                cmbEspecialidad.SelectedValue == null)
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            try
            {
                Entrenador entrenador = new Entrenador();

                entrenador.EntrenadorID = Convert.ToInt32(
                    dgvEntrenadores.SelectedRows[0]
                    .Cells["EntrenadorID"].Value);

                entrenador.Nombre_completo = txtNombre.Text.Trim();
                entrenador.Numero_documento = txtNumeroDocumento.Text.Trim();
                entrenador.TipoDocumentoID =
                    Convert.ToInt32(cmbTipoDocumento.SelectedValue);
                entrenador.EspecialidadID =
                    Convert.ToInt32(cmbEspecialidad.SelectedValue);

                logEntrenador.Actualizar(entrenador);

                MessageBox.Show("Entrenador actualizado correctamente.");

                ListarEntrenadores();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar entrenador: " + ex.Message);
            }
        }

        // DESHABILITAR ENTRENADOR
        private void btnDeshabilitar_Click(object sender, EventArgs e)
        {
            if (dgvEntrenadores.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un entrenador.");
                return;
            }

            int entrenadorID = Convert.ToInt32(
                dgvEntrenadores.SelectedRows[0]
                .Cells["EntrenadorID"].Value);

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de deshabilitar este entrenador?",
                "Confirmar operación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    logEntrenador.Deshabilitar(entrenadorID);

                    MessageBox.Show("Entrenador deshabilitado correctamente.");

                    ListarEntrenadores();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al deshabilitar entrenador: " + ex.Message);
                }
            }
        }

        // LIMPIAR CAMPOS
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            dgvEntrenadores.ClearSelection();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtNumeroDocumento.Clear();

            if (cmbTipoDocumento.Items.Count > 0)
                cmbTipoDocumento.SelectedIndex = 0;

            if (cmbEspecialidad.Items.Count > 0)
                cmbEspecialidad.SelectedIndex = 0;
        }
    }
}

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
    public partial class FrmCliente : Form
    {
        public FrmCliente()
        {

            InitializeComponent();

            CargarTiposDocumento();
            ListarClientes();
        }

        private LogCliente logCliente = new LogCliente();
        private LogTipoDocumento logTipoDocumento = new LogTipoDocumento();


        private void FrmCliente_Load(object sender, EventArgs e)
        {

        }
 
       
        private void CargarTiposDocumento()
        {
            cmbTipoDocumento.DataSource = logTipoDocumento.Listar();
            cmbTipoDocumento.DisplayMember = "Nombre";
            cmbTipoDocumento.ValueMember = "TipoDocumentoID";
        }

        private void ListarClientes()
        {
            dgvClientes.DataSource = logCliente.Listar();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
       
            if (txtNombre.Text.Trim() == "" ||
                txtNumeroDocumento.Text.Trim() == "" ||
                txtTelefono.Text.Trim() == "" ||
                cmbTipoDocumento.SelectedValue == null)
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            Cliente cliente = new Cliente();

            cliente.Nombre_completo = txtNombre.Text.Trim();
            cliente.Numero_documento = txtNumeroDocumento.Text.Trim();
            cliente.Telefono = txtTelefono.Text.Trim();
            cliente.TipoDocumentoID = Convert.ToInt32(cmbTipoDocumento.SelectedValue);

            logCliente.Registrar(cliente);

            MessageBox.Show("Cliente registrado correctamente.");

            ListarClientes();
            LimpiarCampos();
        }
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtNumeroDocumento.Clear();
            txtTelefono.Clear();

            if (cmbTipoDocumento.Items.Count > 0)
                cmbTipoDocumento.SelectedIndex = 0;
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];

                txtNombre.Text = fila.Cells["Nombre_completo"].Value.ToString();
                txtNumeroDocumento.Text = fila.Cells["Numero_documento"].Value.ToString();
                txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();

                cmbTipoDocumento.SelectedValue =
                    Convert.ToInt32(fila.Cells["TipoDocumentoID"].Value);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            Cliente cliente = new Cliente();

            cliente.ClienteID = Convert.ToInt32(
                dgvClientes.CurrentRow.Cells["ClienteID"].Value);

            cliente.Nombre_completo = txtNombre.Text.Trim();
            cliente.Numero_documento = txtNumeroDocumento.Text.Trim();
            cliente.Telefono = txtTelefono.Text.Trim();
            cliente.TipoDocumentoID = Convert.ToInt32(cmbTipoDocumento.SelectedValue);

            logCliente.Actualizar(cliente);

            MessageBox.Show("Cliente actualizado correctamente.");

            ListarClientes();
            LimpiarCampos();
        }

        private void btnDeshabilitar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            int clienteID = Convert.ToInt32(
                dgvClientes.CurrentRow.Cells["ClienteID"].Value);

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de deshabilitar este cliente?",
                "Confirmar operación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                logCliente.Deshabilitar(clienteID);

                MessageBox.Show("Cliente deshabilitado correctamente.");

                ListarClientes();
                LimpiarCampos();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            dgvClientes.ClearSelection();
        }
    }
}

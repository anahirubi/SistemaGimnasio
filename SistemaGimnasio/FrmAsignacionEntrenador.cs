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
    public partial class FrmAsignacionEntrenador : Form
    {
        private LogAsignacionEntrenador logAsignacion =
            new LogAsignacionEntrenador();

        private LogCliente logCliente = new LogCliente();
        private LogEntrenador logEntrenador = new LogEntrenador();

        public FrmAsignacionEntrenador()
        {
            InitializeComponent();

            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEntrenador.DropDownStyle = ComboBoxStyle.DropDownList;

            dtpFechaFin.ShowCheckBox = true;
            dtpFechaFin.Checked = false;

            btnRegistrar.Click += btnRegistrar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnBuscarCliente.Click += btnBuscarCliente_Click;

            cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;

            CargarEntrenadores();
            ListarAsignaciones();
        }



        // CARGAR ENTRENADORES
        private void CargarEntrenadores()
        {
            DataTable entrenadores = logEntrenador.Listar();

            DataView vista = new DataView(entrenadores);
            vista.RowFilter = "Estado = 1";

            cmbEntrenador.DataSource = vista;
            cmbEntrenador.DisplayMember = "Nombre_completo";
            cmbEntrenador.ValueMember = "EntrenadorID";
        }

        // LISTAR ASIGNACIONES
        private void ListarAsignaciones()
        {
            dgvAsignaciones.DataSource = logAsignacion.Listar();
            dgvAsignaciones.ClearSelection();
        }

        // VALIDAR DATOS
        private bool ValidarDatos()
        {
            if (cmbCliente.SelectedValue == null ||
                cmbEntrenador.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente y un entrenador.");
                return false;
            }

            if (dtpFechaInicio.Value.Date < dtpFechaAsignacion.Value.Date)
            {
                MessageBox.Show(
                    "La fecha de inicio no puede ser anterior a la fecha de asignación.");

                return false;
            }

            if (dtpFechaFin.Checked &&
                dtpFechaFin.Value.Date < dtpFechaInicio.Value.Date)
            {
                MessageBox.Show(
                    "La fecha de fin no puede ser anterior a la fecha de inicio.");

                return false;
            }

            return true;
        }

        // CREAR OBJETO ASIGNACION
        private AsignacionEntrenador ObtenerAsignacion()
        {
            AsignacionEntrenador asignacion =
                new AsignacionEntrenador();

            asignacion.ClienteID =
                Convert.ToInt32(cmbCliente.SelectedValue);

            asignacion.EntrenadorID =
                Convert.ToInt32(cmbEntrenador.SelectedValue);

            asignacion.FechaAsignacion =
                dtpFechaAsignacion.Value.Date;

            asignacion.FechaInicio =
                dtpFechaInicio.Value.Date;

            asignacion.FechaFin = dtpFechaFin.Checked
                ? dtpFechaFin.Value.Date
                : (DateTime?)null;

            return asignacion;
        }

        // REGISTRAR ASIGNACION
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null || cmbEntrenador.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente y un entrenador.");
                return;
            }

            if (!ValidarDatos())
                return;

            if (!TieneMembresiaVigente())
            {
                MessageBox.Show("El cliente no tiene una membresía vigente. No se puede realizar la asignación.");
                return;
            }
            int entrenadorID = Convert.ToInt32(cmbEntrenador.SelectedValue);

            DateTime fechaInicio = dtpFechaInicio.Value.Date;

            DateTime? fechaFin = dtpFechaFin.Checked
                ? dtpFechaFin.Value.Date
                : (DateTime?)null;

            bool disponible = logAsignacion.VerificarDisponibilidad(
                entrenadorID,
                fechaInicio,
                fechaFin);

            if (!disponible)
            {
                MessageBox.Show("El entrenador no está disponible en ese periodo.");
                return;
            }

            AsignacionEntrenador asignacion = ObtenerAsignacion();

            logAsignacion.Registrar(asignacion);

            MessageBox.Show("Asignación registrada correctamente.");

            ListarAsignaciones();
            LimpiarCampos();
        }



        // CANCELAR ASIGNACION

        private bool TieneMembresiaVigente()
        {
            if (cmbCliente.SelectedValue == null ||
                !(cmbCliente.SelectedValue is int))
            {
                return false;
            }

            int clienteID = Convert.ToInt32(cmbCliente.SelectedValue);

            DataTable membresia =
                logAsignacion.ConsultarMembresiaVigente(clienteID);

            return membresia.Rows.Count > 0;
        }

        // LIMPIAR CAMPOS
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            dgvAsignaciones.ClearSelection();
        }

        private void LimpiarCampos()
        {
            if (cmbCliente.Items.Count > 0)
                cmbCliente.SelectedIndex = 0;

            if (cmbEntrenador.Items.Count > 0)
                cmbEntrenador.SelectedIndex = 0;

            dtpFechaAsignacion.Value = DateTime.Today;
            dtpFechaInicio.Value = DateTime.Today;

            dtpFechaFin.Value = DateTime.Today;
            dtpFechaFin.Checked = false;
        }

        private void FrmAsignacionEntrenador_Load(object sender, EventArgs e)
        {

        }

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            string busqueda = txtBuscarCliente.Text.Trim();

            if (string.IsNullOrWhiteSpace(busqueda))
            {
                MessageBox.Show("Ingrese el nombre o documento del cliente.");
                return;
            }

            DataTable clientes = logAsignacion.BuscarClientePorDocumentoNombre(busqueda);

            if (clientes.Rows.Count == 0)
            {
                MessageBox.Show("No se encontraron clientes.");
                cmbCliente.DataSource = null;
                txtPlan.Clear();
                txtVigencia.Clear();
                return;
            }

            cmbCliente.DataSource = clientes;
            cmbCliente.DisplayMember = "Nombre_completo";
            cmbCliente.ValueMember = "ClienteID";
            cmbCliente.SelectedIndex = 0;
        }

        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null)
                return;

            if (!(cmbCliente.SelectedValue is int))
                return;

            int clienteID = Convert.ToInt32(cmbCliente.SelectedValue);

            DataTable membresia = logAsignacion.ConsultarMembresiaVigente(clienteID);

            txtPlan.Clear();
            txtVigencia.Clear();

            if (membresia.Rows.Count == 0)
            {
                MessageBox.Show("El cliente no tiene una membresía vigente.");
                return;
            }

            DataRow fila = membresia.Rows[0];

            txtPlan.Text = fila["PlanNombre"].ToString();

            DateTime inicio = Convert.ToDateTime(fila["FechaInicio"]);
            DateTime fin = Convert.ToDateTime(fila["FechaFin"]);

            txtVigencia.Text = inicio.ToString("dd/MM/yyyy")
                             + " al "
                             + fin.ToString("dd/MM/yyyy");
        }
    }
}
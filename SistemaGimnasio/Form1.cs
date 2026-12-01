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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            FrmCliente formulario = new FrmCliente();
            formulario.ShowDialog();
        }

        private void btnEntrenadores_Click(object sender, EventArgs e)
        {
            FrmEntrenador formulario = new FrmEntrenador();
            formulario.ShowDialog();
        }

        private void btnAsignaciones_Click(object sender, EventArgs e)
        {
            FrmAsignacionEntrenador formulario = new FrmAsignacionEntrenador();
            formulario.ShowDialog();
        }

        private void btnEvaluaciones_Click(object sender, EventArgs e)
        {

            FrmRutina formulario = new FrmRutina();
            formulario.ShowDialog();

        }

        private void btnRutinas_Click(object sender, EventArgs e)
        {
            FrmEvaluacionFisica formulario = new FrmEvaluacionFisica();
            formulario.ShowDialog();
        }

        private void btnCategoria_Click(object sender, EventArgs e)
        {
            frmCategoria formulario = new frmCategoria();
            formulario.ShowDialog();
        }

        private void btnZona_Click(object sender, EventArgs e)
        {
            frmZona formulario = new frmZona();
            formulario.ShowDialog();
        }

        private void btnMaquina_Click(object sender, EventArgs e)
        {
            frmMaquina formulario = new frmMaquina();
            formulario.ShowDialog();
        }
    }
}

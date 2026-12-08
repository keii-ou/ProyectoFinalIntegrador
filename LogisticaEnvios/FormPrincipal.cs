using System;
using System.Windows.Forms;
using LogisticaEnvios.Servicios;

namespace LogisticaEnvios
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_Activated(object sender, EventArgs e)
        {
            ActualizarResumen();
        }

        private void ActualizarResumen()
        {
            SistemaLogistico sistema = SistemaLogistico.Actual;
            tslResumen.Text = "Pedidos: " + sistema.Pedidos.Count
                + "   |   Buffer: " + sistema.BufferRecepcion.Cantidad + " de " + sistema.BufferRecepcion.Capacidad
                + "   |   Cola de despacho: " + sistema.ColaDespacho.Cantidad
                + "   |   Auditoría: " + sistema.Auditoria.Cantidad + " registros";
        }

        private void AbrirModulo(Form formulario)
        {
            using (formulario)
            {
                formulario.ShowDialog(this);
            }
            ActualizarResumen();
        }

        private void btnRecepcion_Click(object sender, EventArgs e)
        {
            AbrirModulo(new FormRecepcion());
        }

        private void btnDespacho_Click(object sender, EventArgs e)
        {
            AbrirModulo(new FormDespacho());
        }

        private void btnCatalogo_Click(object sender, EventArgs e)
        {
            AbrirModulo(new FormCatalogo());
        }

        private void btnRutas_Click(object sender, EventArgs e)
        {
            AbrirModulo(new FormRutas());
        }

        private void btnOrdenamiento_Click(object sender, EventArgs e)
        {
            AbrirModulo(new FormOrdenamiento());
        }

        private void btnPruebas_Click(object sender, EventArgs e)
        {
            AbrirModulo(new FormPruebas());
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "Se borrarán pedidos, auditoría y cambios hechos a la red de vías. ¿Continuar?",
                "Reiniciar datos", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                SistemaLogistico.Reiniciar();
                ActualizarResumen();
            }
        }
    }
}

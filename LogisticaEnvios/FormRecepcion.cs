using System;
using System.Linq;
using System.Windows.Forms;
using LogisticaEnvios.Excepciones;
using LogisticaEnvios.Modelos;
using LogisticaEnvios.Servicios;
using LogisticaEnvios.Utilidades;

namespace LogisticaEnvios
{
    public partial class FormRecepcion : Form
    {
        private readonly Random azar = new Random();

        public FormRecepcion()
        {
            InitializeComponent();
        }

        private SistemaLogistico Sistema
        {
            get { return SistemaLogistico.Actual; }
        }

        private void FormRecepcion_Load(object sender, EventArgs e)
        {
            cmbCliente.DisplayMember = "Nombre";
            cmbCliente.DataSource = Sistema.Clientes.ToList();
            cmbServicio.SelectedIndex = 1;

            pbBuffer.Maximum = Sistema.BufferRecepcion.Capacidad;
            int bytesBuffer = Sistema.BufferRecepcion.Capacidad * IntPtr.Size;
            lblMemoria.Text = "Memoria: el buffer es un arreglo estático de " + Sistema.BufferRecepcion.Capacidad
                + " referencias (" + bytesBuffer + " bytes con " + IntPtr.Size + " B por referencia), reservado una sola vez "
                + "y sin crecer; así el consumo es predecible y acotado. La cola de despacho, en cambio, es un montículo "
                + "dinámico que duplica su arreglo cuando se llena.";
            RefrescarVista();
        }

        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            Cliente cliente = cmbCliente.SelectedItem as Cliente;
            if (cliente != null)
                txtCodigoPostal.Text = cliente.CodigoPostal.ToString();
        }

        private void RefrescarVista()
        {
            int ocupados = Sistema.BufferRecepcion.Cantidad;
            pbBuffer.Value = ocupados;
            lblOcupacion.Text = "Ocupación: " + ocupados + " de " + Sistema.BufferRecepcion.Capacidad + " espacios";

            Tablas.Enlazar(dgvPedidos, Sistema.Pedidos.Select(p => new
            {
                Guía = p.Guia,
                Cliente = p.Cliente.Nombre,
                Descripción = p.Paquete.Descripcion,
                Peso_kg = p.Paquete.PesoKg,
                Código_postal = p.Paquete.CodigoPostal,
                Servicio = p.Paquete.Servicio.ToString(),
                Estado = p.Estado.ToString()
            }).ToList());
        }

        private void MostrarAviso(string texto)
        {
            MessageBox.Show(texto, "Recepción", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                int codigoPostal;
                if (!int.TryParse(txtCodigoPostal.Text.Trim(), out codigoPostal))
                    throw new ValidacionException("El código postal debe ser numérico de 5 dígitos.");

                TipoServicio servicio = cmbServicio.SelectedIndex == 0 ? TipoServicio.Express : TipoServicio.Estandar;
                Pedido pedido = Sistema.RegistrarPedido(cmbCliente.SelectedItem as Cliente,
                    txtDescripcion.Text, (double)nudPeso.Value, codigoPostal, servicio);

                lblMensaje.Text = "Pedido registrado con la guía " + pedido.Guia + " (" + servicio + ").";
                txtDescripcion.Clear();
            }
            catch (ValidacionException ex)
            {
                MostrarAviso(ex.Message);
            }
            catch (BufferLlenoException ex)
            {
                MostrarAviso(ex.Message + " Procesa el buffer antes de registrar más pedidos.");
            }
            RefrescarVista();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            int creados = Sistema.GenerarPedidosDemo(8, azar);
            lblMensaje.Text = "Se generaron " + creados + " pedidos de demostración.";
            if (creados < 8)
                MostrarAviso("El buffer se llenó: solo se pudieron generar " + creados + " pedidos.");
            RefrescarVista();
        }

        private void btnProcesarUno_Click(object sender, EventArgs e)
        {
            try
            {
                Pedido pedido = Sistema.ProcesarSiguienteDelBuffer();
                lblMensaje.Text = "La guía " + pedido.Guia + " pasó a la cola de despacho.";
            }
            catch (ColaVaciaException)
            {
                MostrarAviso("El buffer de recepción está vacío.");
            }
            RefrescarVista();
        }

        private void btnProcesarTodo_Click(object sender, EventArgs e)
        {
            int procesados = Sistema.ProcesarBuffer();
            lblMensaje.Text = "Se pasaron " + procesados + " pedidos a la cola de despacho.";
            RefrescarVista();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (dgvPedidos.SelectedRows.Count == 0)
            {
                MostrarAviso("Selecciona un pedido de la tabla.");
                return;
            }

            int guia = Convert.ToInt32(dgvPedidos.SelectedRows[0].Cells["Guía"].Value);
            DialogResult respuesta = MessageBox.Show("¿Cancelar el pedido con guía " + guia + "?",
                "Cancelar pedido", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                Sistema.CancelarPedido(guia);
                lblMensaje.Text = "Pedido " + guia + " cancelado.";
            }
            catch (ValidacionException ex)
            {
                MostrarAviso(ex.Message);
            }
            RefrescarVista();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            RefrescarVista();
        }
    }
}

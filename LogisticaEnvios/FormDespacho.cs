using System;
using System.Linq;
using System.Windows.Forms;
using LogisticaEnvios.Excepciones;
using LogisticaEnvios.Modelos;
using LogisticaEnvios.Servicios;
using LogisticaEnvios.Utilidades;

namespace LogisticaEnvios
{
    public partial class FormDespacho : Form
    {
        public FormDespacho()
        {
            InitializeComponent();
        }

        private SistemaLogistico Sistema
        {
            get { return SistemaLogistico.Actual; }
        }

        private Vehiculo VehiculoSeleccionado
        {
            get { return cmbVehiculo.SelectedItem as Vehiculo; }
        }

        private void FormDespacho_Load(object sender, EventArgs e)
        {
            cmbVehiculo.DataSource = Sistema.Flota.ToList();
            RefrescarVista();
        }

        private void cmbVehiculo_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtHojaRuta.Clear();
            RefrescarVista();
        }

        private void RefrescarVista()
        {
            Pedido[] enCola = Sistema.ColaDespacho.ObtenerOrdenado();
            gbCola.Text = "Cola de prioridad de despacho (montículo binario): " + enCola.Length + " pedidos";
            Tablas.Enlazar(dgvCola, enCola.Select((p, i) => new
            {
                Orden = i + 1,
                Guía = p.Guia,
                Servicio = p.Paquete.Servicio.ToString(),
                Peso_kg = p.Paquete.PesoKg,
                Destino = p.Cliente.Nombre,
                Llegada = p.Secuencia
            }).ToList());

            Vehiculo vehiculo = VehiculoSeleccionado;
            if (vehiculo != null)
            {
                lblCapacidad.Text = "Capacidad " + vehiculo.CapacidadKg.ToString("0") + " kg  |  carga "
                    + vehiculo.CargaActual.ToString("0.#") + " kg  |  disponible " + vehiculo.Disponible.ToString("0.#") + " kg";
                pbCarga.Value = (int)Math.Min(100, Math.Round(vehiculo.CargaActual / vehiculo.CapacidadKg * 100));

                Tablas.Enlazar(dgvCarga, vehiculo.Carga.Select(p => new
                {
                    Guía = p.Guia,
                    Servicio = p.Paquete.Servicio.ToString(),
                    Peso_kg = p.Paquete.PesoKg,
                    Destino = p.Cliente.Nombre,
                    Nodo = Sistema.Red.ObtenerNodo(p.Cliente.NodoId).Nombre
                }).ToList());
            }

            Tablas.Enlazar(dgvAuditoria, Sistema.Auditoria.ToArray().Select(a => new
            {
                Hora = a.Fecha.ToString("HH:mm:ss"),
                Acción = a.Accion.ToString(),
                Guía = a.Pedido.Guia,
                Detalle = a.Detalle,
                Reversible = a.EsReversible ? "Sí" : "No"
            }).ToList());
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            try
            {
                ResultadoCarga resultado = Sistema.CargarVehiculo(VehiculoSeleccionado);
                tslEstado.Text = "Se cargaron " + resultado.Cargados.Count + " pedidos. " + resultado.Motivo;
            }
            catch (ValidacionException ex)
            {
                MessageBox.Show(ex.Message, "Despacho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            RefrescarVista();
        }

        private void btnHojaRuta_Click(object sender, EventArgs e)
        {
            Vehiculo vehiculo = VehiculoSeleccionado;
            if (vehiculo == null)
                return;

            HojaRuta hoja = PlanificadorRutas.Generar(Sistema.Red, SistemaLogistico.NodoAlmacenCentral, vehiculo);
            txtHojaRuta.Text = hoja.ComoTexto(Sistema.Red);
            tslEstado.Text = "Hoja de ruta generada con Dijkstra para " + vehiculo.Nombre + ".";
        }

        private void btnEntregar_Click(object sender, EventArgs e)
        {
            Vehiculo vehiculo = VehiculoSeleccionado;
            if (vehiculo == null || vehiculo.Carga.Count == 0)
            {
                MessageBox.Show("El vehículo seleccionado no tiene carga.", "Despacho", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            HojaRuta hoja = PlanificadorRutas.Generar(Sistema.Red, SistemaLogistico.NodoAlmacenCentral, vehiculo);
            if (hoja.NoAlcanzables.Count > 0)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Hay destinos sin ruta disponible. ¿Marcar todo como entregado de todos modos?",
                    "Entrega", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (respuesta != DialogResult.Yes)
                    return;
            }

            int entregados = Sistema.EntregarCarga(vehiculo);
            tslEstado.Text = "Se entregaron " + entregados + " pedidos de " + vehiculo.Nombre + ".";
            txtHojaRuta.Clear();
            RefrescarVista();
        }

        private void btnDeshacer_Click(object sender, EventArgs e)
        {
            try
            {
                string mensaje;
                Sistema.DeshacerUltimaOperacion(out mensaje);
                tslEstado.Text = mensaje;
            }
            catch (PilaVaciaException)
            {
                tslEstado.Text = "No hay operaciones por deshacer.";
            }
            RefrescarVista();
        }
    }
}

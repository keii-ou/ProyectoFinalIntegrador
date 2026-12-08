using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using LogisticaEnvios.Algoritmos;
using LogisticaEnvios.Modelos;
using LogisticaEnvios.Servicios;
using LogisticaEnvios.Utilidades;

namespace LogisticaEnvios
{
    public partial class FormCatalogo : Form
    {
        public FormCatalogo()
        {
            InitializeComponent();
        }

        private SistemaLogistico Sistema
        {
            get { return SistemaLogistico.Actual; }
        }

        private void FormCatalogo_Load(object sender, EventArgs e)
        {
            cmbTamano.SelectedIndex = 0;
            ActualizarEstructuras();
        }

        private void ActualizarEstructuras()
        {
            lblEstructuras.Text = "Índices actuales: ABB con " + Sistema.IndiceArbol.Cantidad + " nodos (altura "
                + Sistema.IndiceArbol.Altura() + ")  |  tabla hash con " + Sistema.IndiceHash.Cantidad
                + " claves en " + Sistema.IndiceHash.Capacidad + " cubetas (cadena más larga: "
                + Sistema.IndiceHash.LongitudMaximaCadena() + ")";
        }

        private void Buscar(string metodo, string nombreMetodo)
        {
            int guia;
            if (!int.TryParse(txtGuia.Text.Trim(), out guia))
            {
                MessageBox.Show("Escribe un número de guía válido, por ejemplo 1001.", "Búsqueda",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int comparaciones;
            Pedido pedido;
            Stopwatch reloj = Stopwatch.StartNew();
            if (metodo == "arbol")
                pedido = Sistema.BuscarEnArbol(guia, out comparaciones);
            else if (metodo == "hash")
                pedido = Sistema.BuscarEnHash(guia, out comparaciones);
            else
                pedido = Sistema.BuscarSecuencial(guia, out comparaciones);
            reloj.Stop();

            double microsegundos = reloj.Elapsed.TotalMilliseconds * 1000.0;
            lblMetricas.Text = nombreMetodo + ": " + comparaciones + " comparaciones en "
                + microsegundos.ToString("0.00") + " µs";

            if (pedido == null)
            {
                txtDetalle.Text = "No existe un pedido con la guía " + guia + ".";
            }
            else
            {
                txtDetalle.Text = "Guía " + pedido.Guia + " | " + pedido.Paquete.Descripcion + " | "
                    + pedido.Paquete.PesoKg.ToString("0.##") + " kg | " + pedido.Paquete.Servicio + Environment.NewLine
                    + "Cliente: " + pedido.Cliente.Nombre + " | " + pedido.Cliente.Direccion + Environment.NewLine
                    + "Código postal " + pedido.Paquete.CodigoPostal + " | Estado: " + pedido.Estado;
            }
            ActualizarEstructuras();
        }

        private void btnBuscarArbol_Click(object sender, EventArgs e)
        {
            Buscar("arbol", "Árbol binario de búsqueda");
        }

        private void btnBuscarHash_Click(object sender, EventArgs e)
        {
            Buscar("hash", "Tabla hash");
        }

        private void btnBuscarSecuencial_Click(object sender, EventArgs e)
        {
            Buscar("secuencial", "Búsqueda secuencial");
        }

        private async void btnRendimiento_Click(object sender, EventArgs e)
        {
            int n = int.Parse(cmbTamano.Text);
            int busquedas = (int)nudBusquedas.Value;

            btnRendimiento.Enabled = false;
            UseWaitCursor = true;
            lblAltura.Text = "Calculando...";
            try
            {
                int altura = 0;
                List<MedicionBusqueda> mediciones = await Task.Run(() =>
                {
                    int alturaLocal;
                    List<MedicionBusqueda> resultado = BancoPruebas.CompararBusquedas(n, busquedas, out alturaLocal);
                    altura = alturaLocal;
                    return resultado;
                });

                Tablas.Enlazar(dgvRendimiento, mediciones.Select(m => new
                {
                    Estructura = m.Estructura,
                    Elementos = m.N,
                    Búsquedas = m.Busquedas,
                    Tiempo_total_ms = Math.Round(m.TiempoTotalMs, 2),
                    Micros_por_búsqueda = Math.Round(m.MicrosPorBusqueda, 3),
                    Comparaciones_promedio = Math.Round(m.ComparacionesPromedio, 1),
                    Complejidad = m.Complejidad
                }).ToList());

                lblAltura.Text = "Altura del ABB: " + altura + " (log2 n = " + Math.Log(n, 2).ToString("0.0") + ")";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Banco de pruebas", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRendimiento.Enabled = true;
                UseWaitCursor = false;
            }
        }
    }
}

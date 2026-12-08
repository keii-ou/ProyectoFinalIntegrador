using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using LogisticaEnvios.Algoritmos;
using LogisticaEnvios.Modelos;
using LogisticaEnvios.Servicios;
using LogisticaEnvios.Utilidades;

namespace LogisticaEnvios
{
    public partial class FormOrdenamiento : Form
    {
        public FormOrdenamiento()
        {
            InitializeComponent();
        }

        private SistemaLogistico Sistema
        {
            get { return SistemaLogistico.Actual; }
        }

        private void FormOrdenamiento_Load(object sender, EventArgs e)
        {
            cmbCriterio.SelectedIndex = 0;
        }

        private void btnOrdenarPedidos_Click(object sender, EventArgs e)
        {
            if (Sistema.Pedidos.Count == 0)
            {
                MessageBox.Show("Aún no hay pedidos. Genera algunos en el módulo de recepción.", "Ordenamiento",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Pedido[] arreglo = Sistema.Pedidos.ToArray();
            Comparison<Pedido> comparador;
            switch (cmbCriterio.SelectedIndex)
            {
                case 0:
                    comparador = (a, b) => a.Paquete.PesoKg.CompareTo(b.Paquete.PesoKg);
                    break;
                case 1:
                    comparador = (a, b) => a.Paquete.CodigoPostal.CompareTo(b.Paquete.CodigoPostal);
                    break;
                default:
                    comparador = Pedido.CompararParaDespacho;
                    break;
            }

            Stopwatch reloj = Stopwatch.StartNew();
            Ordenamiento.QuickSort(arreglo, comparador);
            reloj.Stop();

            Tablas.Enlazar(dgvOrdenados, arreglo.Select(p => new
            {
                Guía = p.Guia,
                Peso_kg = p.Paquete.PesoKg,
                Código_postal = p.Paquete.CodigoPostal,
                Servicio = p.Paquete.Servicio.ToString(),
                Cliente = p.Cliente.Nombre
            }).ToList());
            lblTiempoLocal.Text = "QuickSort de " + arreglo.Length + " pedidos en "
                + reloj.Elapsed.TotalMilliseconds.ToString("0.000") + " ms";
        }

        private async void btnEjecutarBanco_Click(object sender, EventArgs e)
        {
            bool quick = chkQuick.Checked;
            bool merge = chkMerge.Checked;
            bool insercion = chkInsercion.Checked;
            if (!quick && !merge && !insercion)
            {
                MessageBox.Show("Selecciona al menos un algoritmo.", "Banco de pruebas",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnEjecutarBanco.Enabled = false;
            pbProgreso.Style = ProgressBarStyle.Marquee;
            pbProgreso.MarqueeAnimationSpeed = 30;
            try
            {
                int[] tamanos = { 10000, 50000, 100000 };
                var progreso = new Progress<string>(texto => lblEstado.Text = texto);
                List<MedicionOrdenamiento> mediciones = await Task.Run(
                    () => BancoPruebas.EjecutarOrdenamientos(tamanos, quick, merge, insercion, progreso));

                MostrarResultados(mediciones);
                lblEstado.Text = "Banco de pruebas terminado.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Banco de pruebas", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                pbProgreso.Style = ProgressBarStyle.Blocks;
                pbProgreso.Value = 0;
                btnEjecutarBanco.Enabled = true;
            }
        }

        private void MostrarResultados(List<MedicionOrdenamiento> mediciones)
        {
            Tablas.Enlazar(dgvMediciones, mediciones.Select(m => new
            {
                Algoritmo = m.Algoritmo,
                Elementos = m.N,
                Tiempo_ms = Math.Round(m.TiempoMs, 2),
                CPU_ms = Math.Round(m.CpuMs, 2),
                Complejidad = m.Complejidad
            }).ToList());

            graficaTiempos.Limpiar();
            AgregarSeries(mediciones, BancoPruebas.NombreQuick, Color.FromArgb(31, 119, 180), true, false);
            AgregarSeries(mediciones, BancoPruebas.NombreMerge, Color.FromArgb(44, 160, 44), false, false);
            AgregarSeries(mediciones, BancoPruebas.NombreInsercion, Color.FromArgb(214, 39, 40), true, true);
        }

        // La curva teórica se escala con la primera medición: k * n log n  o  k * n²
        private void AgregarSeries(List<MedicionOrdenamiento> todas, string algoritmo, Color color, bool conTeorica, bool cuadratica)
        {
            List<MedicionOrdenamiento> propias = todas.Where(m => m.Algoritmo == algoritmo).OrderBy(m => m.N).ToList();
            if (propias.Count == 0)
                return;

            double[] x = propias.Select(m => (double)m.N).ToArray();
            double[] y = propias.Select(m => m.TiempoMs).ToArray();
            graficaTiempos.AgregarSerie(algoritmo + " (empírico)", color, x, y, false);

            if (!conTeorica)
                return;

            double n0 = x[0];
            double t0 = Math.Max(y[0], 0.01);
            double[] teorico = x.Select(n => cuadratica
                ? t0 * (n * n) / (n0 * n0)
                : t0 * (n * Math.Log(n, 2)) / (n0 * Math.Log(n0, 2))).ToArray();
            graficaTiempos.AgregarSerie(algoritmo + (cuadratica ? " (teórico n²)" : " (teórico n log n)"), color, x, teorico, true);
        }
    }
}

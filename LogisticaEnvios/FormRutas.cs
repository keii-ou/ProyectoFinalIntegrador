using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using LogisticaEnvios.Estructuras;
using LogisticaEnvios.Excepciones;
using LogisticaEnvios.Modelos;
using LogisticaEnvios.Servicios;
using LogisticaEnvios.Utilidades;

namespace LogisticaEnvios
{
    public partial class FormRutas : Form
    {
        public FormRutas()
        {
            InitializeComponent();
        }

        private SistemaLogistico Sistema
        {
            get { return SistemaLogistico.Actual; }
        }

        private void FormRutas_Load(object sender, EventArgs e)
        {
            mapaRed.Grafo = Sistema.Red;

            // cada combo recibe su propio arreglo para que no compartan la selección
            cmbOrigen.DataSource = Sistema.Red.ObtenerNodos();
            cmbDestino.DataSource = Sistema.Red.ObtenerNodos();
            cmbViaA.DataSource = Sistema.Red.ObtenerNodos();
            cmbViaB.DataSource = Sistema.Red.ObtenerNodos();

            cmbDestino.SelectedIndex = 5;
            cmbViaA.SelectedIndex = 0;
            cmbViaB.SelectedIndex = 1;
            Calcular();
        }

        private string Nombre(int id)
        {
            return Sistema.Red.ObtenerNodo(id).Nombre;
        }

        private void Calcular()
        {
            NodoDistribucion origen = cmbOrigen.SelectedItem as NodoDistribucion;
            NodoDistribucion destino = cmbDestino.SelectedItem as NodoDistribucion;
            if (origen == null || destino == null)
                return;

            ResultadoDijkstra resultado = Sistema.Red.CalcularRutasMinimas(origen.Id);
            txtTraza.Text = string.Join(Environment.NewLine, resultado.Traza);

            Tablas.Enlazar(dgvDistancias, Sistema.Red.ObtenerNodos().Select(n => new
            {
                Nodo = n.Nombre,
                Distancia_km = resultado.HayRuta(n.Id) ? resultado.Distancias[n.Id].ToString("0.0") : "∞ (sin ruta)",
                Viene_de = resultado.Previos[n.Id] == -1 ? "-" : Nombre(resultado.Previos[n.Id])
            }).ToList());

            try
            {
                List<int> camino = resultado.ObtenerCamino(destino.Id);
                mapaRed.RutaResaltada = camino;
                txtRuta.Text = ConstruirHoja(camino, resultado.Distancias[destino.Id]);
                tslEstado.Text = "Ruta óptima: " + HojaRuta.CaminoComoTexto(Sistema.Red, camino)
                    + " (" + resultado.Distancias[destino.Id].ToString("0.0") + " km)";
            }
            catch (RutaInexistenteException)
            {
                mapaRed.RutaResaltada = null;
                txtRuta.Text = "No existe ruta entre " + origen.Nombre + " y " + destino.Nombre + " con las vías actuales.";
                tslEstado.Text = "Sin ruta disponible hacia " + destino.Nombre + ".";
            }
            mapaRed.Invalidate();
        }

        private string ConstruirHoja(List<int> camino, double total)
        {
            var texto = new StringBuilder();
            texto.AppendLine("HOJA DE RUTA: " + Nombre(camino[0]) + " → " + Nombre(camino[camino.Count - 1]));
            texto.AppendLine("Distancia total: " + total.ToString("0.0") + " km");
            texto.AppendLine();

            if (camino.Count == 1)
            {
                texto.AppendLine("El origen y el destino son el mismo nodo.");
                return texto.ToString();
            }

            for (int i = 0; i < camino.Count - 1; i++)
            {
                double tramo = Sistema.Red.ObtenerPeso(camino[i], camino[i + 1]);
                texto.AppendLine((i + 1) + ". " + Nombre(camino[i]) + " → " + Nombre(camino[i + 1])
                    + "  (" + tramo.ToString("0.0") + " km)");
            }
            return texto.ToString();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            Calcular();
        }

        private void btnActualizarVia_Click(object sender, EventArgs e)
        {
            NodoDistribucion a = cmbViaA.SelectedItem as NodoDistribucion;
            NodoDistribucion b = cmbViaB.SelectedItem as NodoDistribucion;
            if (a == null || b == null)
                return;

            try
            {
                Sistema.Red.AgregarArista(a.Id, b.Id, (double)nudPesoVia.Value);
                tslEstado.Text = "Vía " + a.Nombre + " - " + b.Nombre + " fijada en " + nudPesoVia.Value.ToString("0.0") + " km.";
            }
            catch (ValidacionException ex)
            {
                MessageBox.Show(ex.Message, "Red logística", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Calcular();
        }

        private void btnCerrarVia_Click(object sender, EventArgs e)
        {
            NodoDistribucion a = cmbViaA.SelectedItem as NodoDistribucion;
            NodoDistribucion b = cmbViaB.SelectedItem as NodoDistribucion;
            if (a == null || b == null)
                return;

            if (!Sistema.Red.EliminarArista(a.Id, b.Id))
            {
                MessageBox.Show("No existe una vía directa entre " + a.Nombre + " y " + b.Nombre + ".",
                    "Red logística", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            tslEstado.Text = "Vía " + a.Nombre + " - " + b.Nombre + " cerrada.";
            Calcular();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LogisticaEnvios.Pruebas;
using LogisticaEnvios.Utilidades;

namespace LogisticaEnvios
{
    public partial class FormPruebas : Form
    {
        public FormPruebas()
        {
            InitializeComponent();
        }

        private void FormPruebas_Load(object sender, EventArgs e)
        {
            EjecutarSuite();
        }

        private void btnEjecutar_Click(object sender, EventArgs e)
        {
            EjecutarSuite();
        }

        private void EjecutarSuite()
        {
            UseWaitCursor = true;
            try
            {
                Stopwatch reloj = Stopwatch.StartNew();
                List<ResultadoPrueba> resultados = SuitePruebas.EjecutarTodas();
                reloj.Stop();

                Tablas.Enlazar(dgvResultados, resultados.Select(r => new
                {
                    Id = r.Id,
                    Módulo = r.Modulo,
                    Tipo = r.Tipo,
                    Descripción = r.Descripcion,
                    Resultado = r.Aprobada ? "APROBADA" : "FALLIDA",
                    Detalle = r.Detalle
                }).ToList());

                foreach (DataGridViewRow fila in dgvResultados.Rows)
                {
                    bool aprobada = Convert.ToString(fila.Cells["Resultado"].Value) == "APROBADA";
                    fila.DefaultCellStyle.BackColor = aprobada ? Color.FromArgb(226, 239, 218) : Color.FromArgb(248, 203, 173);
                }

                int aprobadas = resultados.Count(r => r.Aprobada);
                lblResumen.Text = aprobadas + " de " + resultados.Count + " pruebas aprobadas en "
                    + reloj.Elapsed.TotalSeconds.ToString("0.00") + " s";
            }
            finally
            {
                UseWaitCursor = false;
            }
        }
    }
}

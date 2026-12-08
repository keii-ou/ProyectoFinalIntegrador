using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LogisticaEnvios.Controles
{
    public class GraficaLineas : Control
    {
        private class Serie
        {
            public string Nombre;
            public Color Color;
            public double[] X;
            public double[] Y;
            public bool Discontinua;
        }

        private readonly List<Serie> series = new List<Serie>();

        public string Titulo { get; set; } = "Gráfica";
        public string TituloEjeX { get; set; } = "Eje X";
        public string TituloEjeY { get; set; } = "Eje Y";

        public GraficaLineas()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        public void Limpiar()
        {
            series.Clear();
            Invalidate();
        }

        public void AgregarSerie(string nombre, Color color, double[] x, double[] y, bool discontinua)
        {
            series.Add(new Serie { Nombre = nombre, Color = color, X = x, Y = y, Discontinua = discontinua });
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            const int margenIzquierdo = 80;
            const int margenDerecho = 24;
            const int margenSuperior = 40;
            const int margenInferior = 96;
            var area = new Rectangle(margenIzquierdo, margenSuperior,
                Width - margenIzquierdo - margenDerecho, Height - margenSuperior - margenInferior);

            using (var fuenteTitulo = new Font(Font.FontFamily, 11f, FontStyle.Bold))
            using (var fuentePequena = new Font(Font.FontFamily, 8.5f))
            using (var pincel = new SolidBrush(Color.FromArgb(55, 55, 55)))
            using (var centrado = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(Titulo, fuenteTitulo, pincel, new RectangleF(0, 6, Width, 28), centrado);

                if (area.Width < 60 || area.Height < 60)
                    return;

                if (series.Count == 0)
                {
                    g.DrawString("Ejecuta el banco de pruebas para ver la gráfica.", fuentePequena, pincel,
                        new RectangleF(area.Left, area.Top, area.Width, area.Height), centrado);
                    return;
                }

                double maximoX = 0;
                double maximoY = 0;
                foreach (Serie serie in series)
                {
                    for (int i = 0; i < serie.X.Length; i++)
                    {
                        if (serie.X[i] > maximoX)
                            maximoX = serie.X[i];
                        if (serie.Y[i] > maximoY)
                            maximoY = serie.Y[i];
                    }
                }
                if (maximoX <= 0)
                    maximoX = 1;
                if (maximoY <= 0)
                    maximoY = 1;
                maximoY *= 1.1;

                using (var lapizEje = new Pen(Color.FromArgb(90, 90, 90), 1.5f))
                using (var lapizRejilla = new Pen(Color.FromArgb(225, 225, 225), 1f))
                {
                    for (int i = 0; i <= 5; i++)
                    {
                        float y = area.Bottom - (float)i / 5f * area.Height;
                        g.DrawLine(lapizRejilla, area.Left, y, area.Right, y);
                        string etiqueta = (maximoY * i / 5).ToString("0.#");
                        SizeF medida = g.MeasureString(etiqueta, fuentePequena);
                        g.DrawString(etiqueta, fuentePequena, pincel, area.Left - medida.Width - 4, y - medida.Height / 2);
                    }

                    g.DrawLine(lapizEje, area.Left, area.Top, area.Left, area.Bottom);
                    g.DrawLine(lapizEje, area.Left, area.Bottom, area.Right, area.Bottom);

                    foreach (double valor in series[0].X)
                    {
                        float x = area.Left + (float)(valor / maximoX) * area.Width;
                        g.DrawLine(lapizEje, x, area.Bottom, x, area.Bottom + 4);
                        string etiqueta = valor.ToString("N0");
                        SizeF medida = g.MeasureString(etiqueta, fuentePequena);
                        g.DrawString(etiqueta, fuentePequena, pincel, x - medida.Width / 2, area.Bottom + 6);
                    }
                }

                g.DrawString(TituloEjeX, fuentePequena, pincel,
                    new RectangleF(area.Left, area.Bottom + 24, area.Width, 18), centrado);

                GraphicsState estado = g.Save();
                g.TranslateTransform(16, area.Top + area.Height / 2f);
                g.RotateTransform(-90);
                g.DrawString(TituloEjeY, fuentePequena, pincel, 0f, 0f, centrado);
                g.Restore(estado);

                foreach (Serie serie in series)
                {
                    var puntos = new PointF[serie.X.Length];
                    for (int i = 0; i < puntos.Length; i++)
                    {
                        puntos[i] = new PointF(
                            area.Left + (float)(serie.X[i] / maximoX) * area.Width,
                            area.Bottom - (float)(serie.Y[i] / maximoY) * area.Height);
                    }

                    using (var lapiz = new Pen(serie.Color, 2.2f))
                    {
                        if (serie.Discontinua)
                            lapiz.DashStyle = DashStyle.Dash;
                        if (puntos.Length > 1)
                            g.DrawLines(lapiz, puntos);
                    }

                    if (!serie.Discontinua)
                    {
                        using (var relleno = new SolidBrush(serie.Color))
                        {
                            foreach (PointF punto in puntos)
                                g.FillEllipse(relleno, punto.X - 4, punto.Y - 4, 8, 8);
                        }
                    }
                }

                // leyenda al pie, con salto de renglón cuando ya no cabe
                float lx = margenIzquierdo;
                float ly = area.Bottom + 46;
                foreach (Serie serie in series)
                {
                    SizeF medida = g.MeasureString(serie.Nombre, fuentePequena);
                    float ancho = 34 + medida.Width + 18;
                    if (lx + ancho > Width - 10 && lx > margenIzquierdo)
                    {
                        lx = margenIzquierdo;
                        ly += 20;
                    }

                    using (var lapiz = new Pen(serie.Color, 2.2f))
                    {
                        if (serie.Discontinua)
                            lapiz.DashStyle = DashStyle.Dash;
                        g.DrawLine(lapiz, lx, ly + 8, lx + 26, ly + 8);
                    }
                    g.DrawString(serie.Nombre, fuentePequena, pincel, lx + 30, ly);
                    lx += ancho;
                }
            }
        }
    }
}

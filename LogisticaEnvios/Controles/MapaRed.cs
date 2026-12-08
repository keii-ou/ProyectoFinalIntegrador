using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LogisticaEnvios.Estructuras;
using LogisticaEnvios.Modelos;

namespace LogisticaEnvios.Controles
{
    public class MapaRed : Control
    {
        // posiciones relativas (0 a 1) de los 14 nodos de la red de demostración
        private static readonly PointF[] Posiciones =
        {
            new PointF(0.50f, 0.50f), new PointF(0.50f, 0.14f), new PointF(0.50f, 0.86f),
            new PointF(0.80f, 0.50f), new PointF(0.20f, 0.50f), new PointF(0.68f, 0.28f),
            new PointF(0.32f, 0.28f), new PointF(0.10f, 0.22f), new PointF(0.90f, 0.28f),
            new PointF(0.92f, 0.74f), new PointF(0.10f, 0.76f), new PointF(0.30f, 0.90f),
            new PointF(0.72f, 0.90f), new PointF(0.32f, 0.68f)
        };

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public GrafoPonderado Grafo { get; set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<int> RutaResaltada { get; set; }

        public MapaRed()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            if (Grafo == null)
                return;

            AristaVial[] aristas = Grafo.ObtenerAristas();
            NodoDistribucion[] nodos = Grafo.ObtenerNodos();

            using (var fuente = new Font(Font.FontFamily, 8f))
            using (var fuenteNegrita = new Font(Font.FontFamily, 8.5f, FontStyle.Bold))
            using (var lapizVia = new Pen(Color.FromArgb(160, 160, 160), 2f))
            using (var lapizRuta = new Pen(Color.FromArgb(214, 39, 40), 4.5f))
            using (var pincelTexto = new SolidBrush(Color.FromArgb(40, 40, 40)))
            using (var pincelPeso = new SolidBrush(Color.FromArgb(70, 70, 70)))
            using (var fondoPeso = new SolidBrush(Color.FromArgb(235, Color.White)))
            {
                foreach (AristaVial arista in aristas)
                {
                    PointF inicio = Punto(arista.Origen);
                    PointF fin = Punto(arista.Destino);
                    g.DrawLine(EstaEnRuta(arista.Origen, arista.Destino) ? lapizRuta : lapizVia, inicio, fin);
                }

                foreach (AristaVial arista in aristas)
                {
                    PointF inicio = Punto(arista.Origen);
                    PointF fin = Punto(arista.Destino);
                    string peso = arista.Peso.ToString("0.#");
                    SizeF medida = g.MeasureString(peso, fuente);
                    float mx = (inicio.X + fin.X) / 2f - medida.Width / 2f;
                    float my = (inicio.Y + fin.Y) / 2f - medida.Height / 2f;
                    g.FillRectangle(fondoPeso, mx, my, medida.Width, medida.Height);
                    g.DrawString(peso, fuente, pincelPeso, mx, my);
                }

                foreach (NodoDistribucion nodo in nodos)
                {
                    PointF centro = Punto(nodo.Id);
                    float radio = nodo.Tipo == TipoNodo.Almacen ? 17f : 13f;

                    using (var relleno = new SolidBrush(ColorDe(nodo.Tipo)))
                        g.FillEllipse(relleno, centro.X - radio, centro.Y - radio, radio * 2, radio * 2);

                    string numero = nodo.Id.ToString();
                    SizeF medidaNumero = g.MeasureString(numero, fuenteNegrita);
                    g.DrawString(numero, fuenteNegrita, Brushes.White,
                        centro.X - medidaNumero.Width / 2f, centro.Y - medidaNumero.Height / 2f);

                    SizeF medidaNombre = g.MeasureString(nodo.Nombre, fuente);
                    g.DrawString(nodo.Nombre, fuente, pincelTexto,
                        centro.X - medidaNombre.Width / 2f, centro.Y + radio + 2);
                }

                DibujarLeyenda(g, fuente, pincelTexto);
            }
        }

        private void DibujarLeyenda(Graphics g, Font fuente, Brush pincelTexto)
        {
            TipoNodo[] tipos = { TipoNodo.Almacen, TipoNodo.Acopio, TipoNodo.Domicilio };
            string[] nombres = { "Almacén central", "Centro de acopio", "Domicilio" };
            for (int i = 0; i < tipos.Length; i++)
            {
                float y = 8 + i * 18;
                using (var relleno = new SolidBrush(ColorDe(tipos[i])))
                    g.FillEllipse(relleno, 8, y, 12, 12);
                g.DrawString(nombres[i], fuente, pincelTexto, 24, y - 1);
            }
        }

        private static Color ColorDe(TipoNodo tipo)
        {
            switch (tipo)
            {
                case TipoNodo.Almacen:
                    return Color.FromArgb(31, 78, 121);
                case TipoNodo.Acopio:
                    return Color.FromArgb(237, 125, 49);
                default:
                    return Color.FromArgb(84, 130, 53);
            }
        }

        private bool EstaEnRuta(int a, int b)
        {
            if (RutaResaltada == null)
                return false;

            for (int i = 0; i < RutaResaltada.Count - 1; i++)
            {
                int x = RutaResaltada[i];
                int y = RutaResaltada[i + 1];
                if ((x == a && y == b) || (x == b && y == a))
                    return true;
            }
            return false;
        }

        private PointF Punto(int id)
        {
            float relativoX;
            float relativoY;
            if (id < Posiciones.Length)
            {
                relativoX = Posiciones[id].X;
                relativoY = Posiciones[id].Y;
            }
            else
            {
                // nodos agregados después se reparten en círculo
                double angulo = id * 0.7;
                relativoX = 0.5f + 0.45f * (float)System.Math.Cos(angulo);
                relativoY = 0.5f + 0.45f * (float)System.Math.Sin(angulo);
            }
            return new PointF(40 + relativoX * (Width - 80), 30 + relativoY * (Height - 80));
        }
    }
}

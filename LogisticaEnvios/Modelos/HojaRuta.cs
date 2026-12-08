using System.Collections.Generic;
using System.Text;
using LogisticaEnvios.Estructuras;

namespace LogisticaEnvios.Modelos
{
    public class TramoRuta
    {
        public int Origen { get; }
        public int Destino { get; }
        public List<int> Camino { get; }
        public double Distancia { get; }
        public List<int> Guias { get; }

        public TramoRuta(int origen, int destino, List<int> camino, double distancia, List<int> guias)
        {
            Origen = origen;
            Destino = destino;
            Camino = camino;
            Distancia = distancia;
            Guias = guias;
        }
    }

    public class HojaRuta
    {
        public List<TramoRuta> Tramos { get; } = new List<TramoRuta>();
        public List<int> NoAlcanzables { get; } = new List<int>();
        public double DistanciaTotal { get; set; }

        public string ComoTexto(GrafoPonderado red)
        {
            if (Tramos.Count == 0 && NoAlcanzables.Count == 0)
                return "El vehículo no tiene carga asignada.";

            var texto = new StringBuilder();
            int parada = 1;
            foreach (TramoRuta tramo in Tramos)
            {
                texto.AppendLine("Parada " + parada + ": " + red.ObtenerNodo(tramo.Destino).Nombre
                    + " (" + tramo.Distancia.ToString("0.0") + " km desde la parada anterior)");
                texto.AppendLine("   Camino: " + CaminoComoTexto(red, tramo.Camino));
                texto.AppendLine("   Guías a entregar: " + string.Join(", ", tramo.Guias));
                parada++;
            }

            foreach (int nodo in NoAlcanzables)
                texto.AppendLine("SIN RUTA hacia " + red.ObtenerNodo(nodo).Nombre + ": revisa las vías cerradas.");

            texto.AppendLine();
            texto.AppendLine("Distancia total recorrida: " + DistanciaTotal.ToString("0.0") + " km");
            return texto.ToString();
        }

        public static string CaminoComoTexto(GrafoPonderado red, List<int> camino)
        {
            var nombres = new List<string>();
            foreach (int id in camino)
                nombres.Add(red.ObtenerNodo(id).Nombre);
            return string.Join(" → ", nombres);
        }
    }
}

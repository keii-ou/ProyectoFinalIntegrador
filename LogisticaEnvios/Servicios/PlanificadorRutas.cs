using System.Collections.Generic;
using LogisticaEnvios.Estructuras;
using LogisticaEnvios.Modelos;

namespace LogisticaEnvios.Servicios
{
    public static class PlanificadorRutas
    {
        // Vecino más cercano: en cada parada se corre Dijkstra y se elige el destino pendiente más próximo
        public static HojaRuta Generar(GrafoPonderado red, int origen, Vehiculo vehiculo)
        {
            var hoja = new HojaRuta();
            var pendientes = new List<int>();
            foreach (Pedido pedido in vehiculo.Carga)
            {
                if (!pendientes.Contains(pedido.Cliente.NodoId))
                    pendientes.Add(pedido.Cliente.NodoId);
            }

            int actual = origen;
            while (pendientes.Count > 0)
            {
                ResultadoDijkstra calculo = red.CalcularRutasMinimas(actual);

                int mejor = -1;
                foreach (int nodo in pendientes)
                {
                    if (!calculo.HayRuta(nodo))
                        continue;
                    if (mejor == -1 || calculo.Distancias[nodo] < calculo.Distancias[mejor])
                        mejor = nodo;
                }

                if (mejor == -1)
                {
                    hoja.NoAlcanzables.AddRange(pendientes);
                    break;
                }

                List<int> camino = calculo.ObtenerCamino(mejor);
                hoja.Tramos.Add(new TramoRuta(actual, mejor, camino, calculo.Distancias[mejor], GuiasDelNodo(vehiculo, mejor)));
                hoja.DistanciaTotal += calculo.Distancias[mejor];
                pendientes.Remove(mejor);
                actual = mejor;
            }

            return hoja;
        }

        private static List<int> GuiasDelNodo(Vehiculo vehiculo, int nodo)
        {
            var guias = new List<int>();
            foreach (Pedido pedido in vehiculo.Carga)
            {
                if (pedido.Cliente.NodoId == nodo)
                    guias.Add(pedido.Guia);
            }
            return guias;
        }
    }
}

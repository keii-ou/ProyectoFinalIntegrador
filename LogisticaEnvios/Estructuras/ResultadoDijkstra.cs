using System;
using System.Collections.Generic;
using LogisticaEnvios.Excepciones;

namespace LogisticaEnvios.Estructuras
{
    public class ResultadoDijkstra
    {
        public int Origen { get; }
        public double[] Distancias { get; }
        public int[] Previos { get; }
        public List<string> Traza { get; }

        public ResultadoDijkstra(int origen, double[] distancias, int[] previos, List<string> traza)
        {
            Origen = origen;
            Distancias = distancias;
            Previos = previos;
            Traza = traza;
        }

        public bool HayRuta(int destino)
        {
            return !double.IsPositiveInfinity(Distancias[destino]);
        }

        public List<int> ObtenerCamino(int destino)
        {
            if (destino < 0 || destino >= Distancias.Length)
                throw new ArgumentOutOfRangeException(nameof(destino));
            if (!HayRuta(destino))
                throw new RutaInexistenteException(Origen, destino);

            var camino = new List<int>();
            ReconstruirRecursivo(destino, camino);
            return camino;
        }

        // Se sube por los predecesores hasta el origen y se agrega al regresar de la recursión
        private void ReconstruirRecursivo(int nodo, List<int> camino)
        {
            if (Previos[nodo] != -1)
                ReconstruirRecursivo(Previos[nodo], camino);
            camino.Add(nodo);
        }
    }
}

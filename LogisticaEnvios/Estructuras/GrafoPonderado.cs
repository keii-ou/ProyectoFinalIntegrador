using System;
using System.Collections.Generic;
using LogisticaEnvios.Excepciones;
using LogisticaEnvios.Modelos;

namespace LogisticaEnvios.Estructuras
{
    // Grafo no dirigido con listas de adyacencia enlazadas (una por nodo)
    public class GrafoPonderado
    {
        private struct ItemCola
        {
            public int Nodo;
            public double Distancia;

            public ItemCola(int nodo, double distancia)
            {
                Nodo = nodo;
                Distancia = distancia;
            }
        }

        private NodoDistribucion[] nodos;
        private AristaVial[] listasAdyacencia;
        private int cantidadNodos;

        public GrafoPonderado(int capacidadInicial = 16)
        {
            if (capacidadInicial < 1)
                capacidadInicial = 1;
            nodos = new NodoDistribucion[capacidadInicial];
            listasAdyacencia = new AristaVial[capacidadInicial];
        }

        public int CantidadNodos
        {
            get { return cantidadNodos; }
        }

        public int AgregarNodo(string nombre, TipoNodo tipo)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ValidacionException("El nodo necesita un nombre.");

            if (cantidadNodos == nodos.Length)
            {
                Array.Resize(ref nodos, nodos.Length * 2);
                Array.Resize(ref listasAdyacencia, listasAdyacencia.Length * 2);
            }

            int id = cantidadNodos;
            nodos[id] = new NodoDistribucion(id, nombre, tipo);
            cantidadNodos++;
            return id;
        }

        public NodoDistribucion ObtenerNodo(int id)
        {
            ValidarNodo(id);
            return nodos[id];
        }

        public NodoDistribucion[] ObtenerNodos()
        {
            var copia = new NodoDistribucion[cantidadNodos];
            Array.Copy(nodos, copia, cantidadNodos);
            return copia;
        }

        // Si la vía ya existe solo se actualiza su peso
        public void AgregarArista(int a, int b, double peso)
        {
            ValidarNodo(a);
            ValidarNodo(b);
            if (a == b)
                throw new ValidacionException("Una vía no puede conectar un nodo consigo mismo.");
            ValidarPeso(peso);

            if (ActualizarPeso(a, b, peso))
                return;

            listasAdyacencia[a] = new AristaVial(a, b, peso, listasAdyacencia[a]);
            listasAdyacencia[b] = new AristaVial(b, a, peso, listasAdyacencia[b]);
        }

        public bool ActualizarPeso(int a, int b, double peso)
        {
            ValidarNodo(a);
            ValidarNodo(b);
            ValidarPeso(peso);

            bool encontrada = false;
            for (AristaVial via = listasAdyacencia[a]; via != null; via = via.Siguiente)
            {
                if (via.Destino == b)
                {
                    via.Peso = peso;
                    encontrada = true;
                    break;
                }
            }
            if (!encontrada)
                return false;

            for (AristaVial via = listasAdyacencia[b]; via != null; via = via.Siguiente)
            {
                if (via.Destino == a)
                {
                    via.Peso = peso;
                    break;
                }
            }
            return true;
        }

        public bool EliminarArista(int a, int b)
        {
            ValidarNodo(a);
            ValidarNodo(b);
            bool primera = QuitarDirigida(a, b);
            bool segunda = QuitarDirigida(b, a);
            return primera || segunda;
        }

        public bool ExisteArista(int a, int b)
        {
            return !double.IsNaN(ObtenerPeso(a, b));
        }

        public double ObtenerPeso(int a, int b)
        {
            ValidarNodo(a);
            ValidarNodo(b);
            for (AristaVial via = listasAdyacencia[a]; via != null; via = via.Siguiente)
            {
                if (via.Destino == b)
                    return via.Peso;
            }
            return double.NaN;
        }

        // Cada vía aparece una sola vez (se toma la dirección origen menor a destino)
        public AristaVial[] ObtenerAristas()
        {
            int total = 0;
            for (int i = 0; i < cantidadNodos; i++)
                for (AristaVial via = listasAdyacencia[i]; via != null; via = via.Siguiente)
                    if (via.Origen < via.Destino)
                        total++;

            var resultado = new AristaVial[total];
            int k = 0;
            for (int i = 0; i < cantidadNodos; i++)
                for (AristaVial via = listasAdyacencia[i]; via != null; via = via.Siguiente)
                    if (via.Origen < via.Destino)
                    {
                        resultado[k] = via;
                        k++;
                    }
            return resultado;
        }

        public ResultadoDijkstra CalcularRutasMinimas(int origen)
        {
            ValidarNodo(origen);

            var distancias = new double[cantidadNodos];
            var previos = new int[cantidadNodos];
            var visitado = new bool[cantidadNodos];
            for (int i = 0; i < cantidadNodos; i++)
            {
                distancias[i] = double.PositiveInfinity;
                previos[i] = -1;
            }
            distancias[origen] = 0;

            var traza = new List<string>();
            traza.Add("Inicio: distancia(" + nodos[origen].Nombre + ") = 0; las demás = ∞");

            // la cola de prioridad propia guarda pares (nodo, distancia); las entradas viejas se descartan al salir
            var cola = new ColaPrioridad<ItemCola>((x, y) => x.Distancia.CompareTo(y.Distancia));
            cola.Encolar(new ItemCola(origen, 0));

            while (!cola.EstaVacia)
            {
                ItemCola actual = cola.Desencolar();
                if (visitado[actual.Nodo])
                    continue;

                visitado[actual.Nodo] = true;
                traza.Add("Se fija " + nodos[actual.Nodo].Nombre + " con distancia " + Km(actual.Distancia) + " km");

                for (AristaVial via = listasAdyacencia[actual.Nodo]; via != null; via = via.Siguiente)
                {
                    if (visitado[via.Destino])
                        continue;

                    double anterior = distancias[via.Destino];
                    double candidata = actual.Distancia + via.Peso;
                    string detalle = "   " + nodos[actual.Nodo].Nombre + " → " + nodos[via.Destino].Nombre
                        + ": " + Km(actual.Distancia) + " + " + Km(via.Peso) + " = " + Km(candidata)
                        + " frente a " + Km(anterior);

                    if (candidata < anterior)
                    {
                        distancias[via.Destino] = candidata;
                        previos[via.Destino] = actual.Nodo;
                        cola.Encolar(new ItemCola(via.Destino, candidata));
                        traza.Add(detalle + "  → mejora, se actualiza");
                    }
                    else
                    {
                        traza.Add(detalle + "  → se conserva");
                    }
                }
            }

            return new ResultadoDijkstra(origen, distancias, previos, traza);
        }

        private bool QuitarDirigida(int origen, int destino)
        {
            AristaVial previa = null;
            for (AristaVial via = listasAdyacencia[origen]; via != null; via = via.Siguiente)
            {
                if (via.Destino == destino)
                {
                    if (previa == null)
                        listasAdyacencia[origen] = via.Siguiente;
                    else
                        previa.Siguiente = via.Siguiente;
                    return true;
                }
                previa = via;
            }
            return false;
        }

        private void ValidarNodo(int id)
        {
            if (id < 0 || id >= cantidadNodos)
                throw new ArgumentOutOfRangeException(nameof(id), "El nodo " + id + " no existe en la red.");
        }

        private static void ValidarPeso(double peso)
        {
            if (double.IsNaN(peso) || double.IsInfinity(peso) || peso <= 0)
                throw new ValidacionException("El peso de la vía debe ser un número positivo (Dijkstra no admite pesos negativos).");
        }

        private static string Km(double valor)
        {
            return double.IsPositiveInfinity(valor) ? "∞" : valor.ToString("0.0");
        }
    }
}

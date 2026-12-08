using System;
using LogisticaEnvios.Excepciones;

namespace LogisticaEnvios.Estructuras
{
    // Montículo binario mínimo: la raíz es siempre el elemento de mayor prioridad
    public class ColaPrioridad<T>
    {
        private T[] monticulo;
        private int cantidad;
        private readonly Comparison<T> comparador;

        public ColaPrioridad(Comparison<T> comparador, int capacidadInicial = 16)
        {
            if (comparador == null)
                throw new ArgumentNullException(nameof(comparador));
            if (capacidadInicial < 1)
                capacidadInicial = 1;

            this.comparador = comparador;
            monticulo = new T[capacidadInicial];
        }

        public int Cantidad
        {
            get { return cantidad; }
        }

        public bool EstaVacia
        {
            get { return cantidad == 0; }
        }

        public void Encolar(T elemento)
        {
            if (cantidad == monticulo.Length)
                Array.Resize(ref monticulo, monticulo.Length * 2);

            monticulo[cantidad] = elemento;
            Subir(cantidad);
            cantidad++;
        }

        public T Desencolar()
        {
            if (cantidad == 0)
                throw new ColaVaciaException();

            T raiz = monticulo[0];
            cantidad--;
            monticulo[0] = monticulo[cantidad];
            monticulo[cantidad] = default(T);
            if (cantidad > 0)
                Bajar(0);
            return raiz;
        }

        public T Frente()
        {
            if (cantidad == 0)
                throw new ColaVaciaException();
            return monticulo[0];
        }

        public bool Remover(Predicate<T> criterio)
        {
            for (int i = 0; i < cantidad; i++)
            {
                if (!criterio(monticulo[i]))
                    continue;

                cantidad--;
                if (i == cantidad)
                {
                    monticulo[i] = default(T);
                    return true;
                }

                monticulo[i] = monticulo[cantidad];
                monticulo[cantidad] = default(T);

                // el que llegó al hueco puede violar el orden hacia arriba o hacia abajo
                if (i > 0 && comparador(monticulo[i], monticulo[(i - 1) / 2]) < 0)
                    Subir(i);
                else
                    Bajar(i);
                return true;
            }
            return false;
        }

        public T[] ObtenerOrdenado()
        {
            var copia = new ColaPrioridad<T>(comparador, Math.Max(cantidad, 1));
            copia.monticulo = (T[])monticulo.Clone();
            copia.cantidad = cantidad;

            var resultado = new T[cantidad];
            for (int i = 0; i < resultado.Length; i++)
                resultado[i] = copia.Desencolar();
            return resultado;
        }

        public void Vaciar()
        {
            Array.Clear(monticulo, 0, cantidad);
            cantidad = 0;
        }

        private void Subir(int indice)
        {
            while (indice > 0)
            {
                int padre = (indice - 1) / 2;
                if (comparador(monticulo[indice], monticulo[padre]) >= 0)
                    break;
                Intercambiar(indice, padre);
                indice = padre;
            }
        }

        private void Bajar(int indice)
        {
            while (true)
            {
                int izquierdo = 2 * indice + 1;
                int derecho = izquierdo + 1;
                int menor = indice;

                if (izquierdo < cantidad && comparador(monticulo[izquierdo], monticulo[menor]) < 0)
                    menor = izquierdo;
                if (derecho < cantidad && comparador(monticulo[derecho], monticulo[menor]) < 0)
                    menor = derecho;
                if (menor == indice)
                    break;

                Intercambiar(indice, menor);
                indice = menor;
            }
        }

        private void Intercambiar(int a, int b)
        {
            T auxiliar = monticulo[a];
            monticulo[a] = monticulo[b];
            monticulo[b] = auxiliar;
        }
    }
}

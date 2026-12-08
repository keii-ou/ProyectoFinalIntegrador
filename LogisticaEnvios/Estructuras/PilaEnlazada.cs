using LogisticaEnvios.Excepciones;

namespace LogisticaEnvios.Estructuras
{
    public class PilaEnlazada<T>
    {
        private class Nodo
        {
            public T Valor;
            public Nodo Siguiente;

            public Nodo(T valor, Nodo siguiente)
            {
                Valor = valor;
                Siguiente = siguiente;
            }
        }

        private Nodo cima;
        private int cantidad;

        public int Cantidad
        {
            get { return cantidad; }
        }

        public bool EstaVacia
        {
            get { return cima == null; }
        }

        public void Apilar(T valor)
        {
            cima = new Nodo(valor, cima);
            cantidad++;
        }

        public T Desapilar()
        {
            if (cima == null)
                throw new PilaVaciaException();

            T valor = cima.Valor;
            cima = cima.Siguiente;
            cantidad--;
            return valor;
        }

        public T Cima()
        {
            if (cima == null)
                throw new PilaVaciaException();
            return cima.Valor;
        }

        // De la cima hacia el fondo, sin modificar la pila
        public T[] ToArray()
        {
            var resultado = new T[cantidad];
            Nodo actual = cima;
            int i = 0;
            while (actual != null)
            {
                resultado[i] = actual.Valor;
                actual = actual.Siguiente;
                i++;
            }
            return resultado;
        }

        public void Vaciar()
        {
            cima = null;
            cantidad = 0;
        }
    }
}

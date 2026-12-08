using System;
using LogisticaEnvios.Excepciones;

namespace LogisticaEnvios.Estructuras
{
    // Buffer estático: la memoria se reserva una sola vez con el tamaño máximo
    public class ColaCircular<T>
    {
        private readonly T[] buffer;
        private int frente;
        private int cantidad;

        public ColaCircular(int capacidad)
        {
            if (capacidad < 1)
                throw new ArgumentOutOfRangeException(nameof(capacidad));
            buffer = new T[capacidad];
        }

        public int Capacidad
        {
            get { return buffer.Length; }
        }

        public int Cantidad
        {
            get { return cantidad; }
        }

        public bool EstaVacia
        {
            get { return cantidad == 0; }
        }

        public bool EstaLlena
        {
            get { return cantidad == buffer.Length; }
        }

        public void Encolar(T elemento)
        {
            if (EstaLlena)
                throw new BufferLlenoException(buffer.Length);

            buffer[(frente + cantidad) % buffer.Length] = elemento;
            cantidad++;
        }

        public T Desencolar()
        {
            if (EstaVacia)
                throw new ColaVaciaException();

            T elemento = buffer[frente];
            buffer[frente] = default(T);
            frente = (frente + 1) % buffer.Length;
            cantidad--;
            return elemento;
        }

        public void InsertarAlFrente(T elemento)
        {
            if (EstaLlena)
                throw new BufferLlenoException(buffer.Length);

            frente = (frente - 1 + buffer.Length) % buffer.Length;
            buffer[frente] = elemento;
            cantidad++;
        }

        public bool Remover(Predicate<T> criterio)
        {
            for (int i = 0; i < cantidad; i++)
            {
                if (!criterio(buffer[(frente + i) % buffer.Length]))
                    continue;

                // se recorren hacia la izquierda los elementos que siguen
                for (int j = i; j < cantidad - 1; j++)
                    buffer[(frente + j) % buffer.Length] = buffer[(frente + j + 1) % buffer.Length];

                buffer[(frente + cantidad - 1) % buffer.Length] = default(T);
                cantidad--;
                return true;
            }
            return false;
        }

        public T[] ToArray()
        {
            var resultado = new T[cantidad];
            for (int i = 0; i < cantidad; i++)
                resultado[i] = buffer[(frente + i) % buffer.Length];
            return resultado;
        }
    }
}

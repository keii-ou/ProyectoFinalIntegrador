using System;
using LogisticaEnvios.Excepciones;

namespace LogisticaEnvios.Estructuras
{
    // Dispersión con encadenamiento separado y crecimiento al superar el factor de carga
    public class TablaHash<TValor>
    {
        private class Entrada
        {
            public int Clave;
            public TValor Valor;
            public Entrada Siguiente;
        }

        private const double FactorCargaMaximo = 0.75;

        private Entrada[] cubetas;
        private int cantidad;

        public TablaHash(int capacidadInicial = 16)
        {
            cubetas = new Entrada[Math.Max(capacidadInicial, 4)];
        }

        public int Cantidad
        {
            get { return cantidad; }
        }

        public int Capacidad
        {
            get { return cubetas.Length; }
        }

        // Método de multiplicación con la constante de Knuth
        private static int Dispersar(int clave, int capacidad)
        {
            uint producto = (uint)clave * 2654435761u;
            return (int)(producto % (uint)capacidad);
        }

        public void Insertar(int clave, TValor valor)
        {
            int indice = Dispersar(clave, cubetas.Length);
            for (Entrada actual = cubetas[indice]; actual != null; actual = actual.Siguiente)
            {
                if (actual.Clave == clave)
                    throw new ClaveDuplicadaException(clave);
            }

            var nueva = new Entrada { Clave = clave, Valor = valor, Siguiente = cubetas[indice] };
            cubetas[indice] = nueva;
            cantidad++;

            if (cantidad > cubetas.Length * FactorCargaMaximo)
                Redimensionar();
        }

        public bool TryBuscar(int clave, out TValor valor, out int comparaciones)
        {
            comparaciones = 0;
            int indice = Dispersar(clave, cubetas.Length);
            for (Entrada actual = cubetas[indice]; actual != null; actual = actual.Siguiente)
            {
                comparaciones++;
                if (actual.Clave == clave)
                {
                    valor = actual.Valor;
                    return true;
                }
            }
            valor = default(TValor);
            return false;
        }

        public bool TryBuscar(int clave, out TValor valor)
        {
            int comparaciones;
            return TryBuscar(clave, out valor, out comparaciones);
        }

        public bool Eliminar(int clave)
        {
            int indice = Dispersar(clave, cubetas.Length);
            Entrada previa = null;
            for (Entrada actual = cubetas[indice]; actual != null; actual = actual.Siguiente)
            {
                if (actual.Clave == clave)
                {
                    if (previa == null)
                        cubetas[indice] = actual.Siguiente;
                    else
                        previa.Siguiente = actual.Siguiente;
                    cantidad--;
                    return true;
                }
                previa = actual;
            }
            return false;
        }

        public int LongitudMaximaCadena()
        {
            int maxima = 0;
            for (int i = 0; i < cubetas.Length; i++)
            {
                int longitud = 0;
                for (Entrada actual = cubetas[i]; actual != null; actual = actual.Siguiente)
                    longitud++;
                if (longitud > maxima)
                    maxima = longitud;
            }
            return maxima;
        }

        private void Redimensionar()
        {
            var nuevas = new Entrada[cubetas.Length * 2];
            for (int i = 0; i < cubetas.Length; i++)
            {
                Entrada actual = cubetas[i];
                while (actual != null)
                {
                    Entrada siguiente = actual.Siguiente;
                    int indice = Dispersar(actual.Clave, nuevas.Length);
                    actual.Siguiente = nuevas[indice];
                    nuevas[indice] = actual;
                    actual = siguiente;
                }
            }
            cubetas = nuevas;
        }
    }
}

using LogisticaEnvios.Excepciones;

namespace LogisticaEnvios.Estructuras
{
    public class ArbolBinarioBusqueda<TValor>
    {
        private class Nodo
        {
            public int Clave;
            public TValor Valor;
            public Nodo Izquierdo;
            public Nodo Derecho;

            public Nodo(int clave, TValor valor)
            {
                Clave = clave;
                Valor = valor;
            }
        }

        private Nodo raiz;
        private int cantidad;

        public int Cantidad
        {
            get { return cantidad; }
        }

        public void Insertar(int clave, TValor valor)
        {
            if (raiz == null)
            {
                raiz = new Nodo(clave, valor);
                cantidad++;
                return;
            }

            Nodo actual = raiz;
            while (true)
            {
                if (clave == actual.Clave)
                    throw new ClaveDuplicadaException(clave);

                if (clave < actual.Clave)
                {
                    if (actual.Izquierdo == null)
                    {
                        actual.Izquierdo = new Nodo(clave, valor);
                        break;
                    }
                    actual = actual.Izquierdo;
                }
                else
                {
                    if (actual.Derecho == null)
                    {
                        actual.Derecho = new Nodo(clave, valor);
                        break;
                    }
                    actual = actual.Derecho;
                }
            }
            cantidad++;
        }

        public bool TryBuscar(int clave, out TValor valor, out int comparaciones)
        {
            comparaciones = 0;
            Nodo actual = raiz;
            while (actual != null)
            {
                comparaciones++;
                if (clave == actual.Clave)
                {
                    valor = actual.Valor;
                    return true;
                }
                actual = clave < actual.Clave ? actual.Izquierdo : actual.Derecho;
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
            Nodo padre = null;
            Nodo actual = raiz;
            while (actual != null && actual.Clave != clave)
            {
                padre = actual;
                actual = clave < actual.Clave ? actual.Izquierdo : actual.Derecho;
            }

            if (actual == null)
                return false;

            if (actual.Izquierdo != null && actual.Derecho != null)
            {
                // con dos hijos se copia el sucesor inorden y se elimina ese nodo
                Nodo padreSucesor = actual;
                Nodo sucesor = actual.Derecho;
                while (sucesor.Izquierdo != null)
                {
                    padreSucesor = sucesor;
                    sucesor = sucesor.Izquierdo;
                }
                actual.Clave = sucesor.Clave;
                actual.Valor = sucesor.Valor;
                padre = padreSucesor;
                actual = sucesor;
            }

            Nodo hijo = actual.Izquierdo != null ? actual.Izquierdo : actual.Derecho;
            if (padre == null)
                raiz = hijo;
            else if (padre.Izquierdo == actual)
                padre.Izquierdo = hijo;
            else
                padre.Derecho = hijo;

            cantidad--;
            return true;
        }

        public int Altura()
        {
            return AlturaRecursiva(raiz);
        }

        public TValor[] ObtenerInorden()
        {
            var resultado = new TValor[cantidad];
            int indice = 0;
            LlenarInorden(raiz, resultado, ref indice);
            return resultado;
        }

        private int AlturaRecursiva(Nodo nodo)
        {
            if (nodo == null)
                return 0;
            int izquierda = AlturaRecursiva(nodo.Izquierdo);
            int derecha = AlturaRecursiva(nodo.Derecho);
            return 1 + (izquierda > derecha ? izquierda : derecha);
        }

        private void LlenarInorden(Nodo nodo, TValor[] destino, ref int indice)
        {
            if (nodo == null)
                return;
            LlenarInorden(nodo.Izquierdo, destino, ref indice);
            destino[indice] = nodo.Valor;
            indice++;
            LlenarInorden(nodo.Derecho, destino, ref indice);
        }
    }
}

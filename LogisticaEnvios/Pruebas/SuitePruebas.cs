using System;
using System.Collections.Generic;
using LogisticaEnvios.Algoritmos;
using LogisticaEnvios.Estructuras;
using LogisticaEnvios.Excepciones;
using LogisticaEnvios.Modelos;
using LogisticaEnvios.Servicios;

namespace LogisticaEnvios.Pruebas
{
    public class ResultadoPrueba
    {
        public string Id { get; set; }
        public string Modulo { get; set; }
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
        public bool Aprobada { get; set; }
        public string Detalle { get; set; }
    }

    public static class SuitePruebas
    {
        private static int contador;

        public static List<ResultadoPrueba> EjecutarTodas()
        {
            contador = 0;
            var resultados = new List<ResultadoPrueba>();
            PruebasPila(resultados);
            PruebasColaPrioridad(resultados);
            PruebasColaCircular(resultados);
            PruebasArbol(resultados);
            PruebasHash(resultados);
            PruebasGrafo(resultados);
            PruebasOrdenamiento(resultados);
            PruebasIntegracion(resultados);
            PruebasEstres(resultados);
            return resultados;
        }

        private static void Ejecutar(List<ResultadoPrueba> lista, string modulo, string tipo, string descripcion, Action prueba)
        {
            contador++;
            var resultado = new ResultadoPrueba
            {
                Id = "CP-" + contador.ToString("00"),
                Modulo = modulo,
                Tipo = tipo,
                Descripcion = descripcion
            };

            try
            {
                prueba();
                resultado.Aprobada = true;
                resultado.Detalle = "Correcta";
            }
            catch (Exception ex)
            {
                resultado.Aprobada = false;
                resultado.Detalle = ex.Message;
            }
            lista.Add(resultado);
        }

        private static Pedido NuevoPedido(int guia, TipoServicio servicio, int secuencia, double peso)
        {
            var cliente = new Cliente(1, "Cliente de prueba", "Calle 1", 5, 20185);
            return new Pedido(new Paquete(guia, "Prueba", peso, 20185, servicio), cliente, secuencia);
        }

        private static Pedido Registrar(SistemaLogistico sistema, int indiceCliente, double peso, TipoServicio servicio)
        {
            Cliente cliente = sistema.Clientes[indiceCliente];
            return sistema.RegistrarPedido(cliente, "Paquete de prueba", peso, cliente.CodigoPostal, servicio);
        }

        private static int[] ClavesBarajadas(int cantidad, int semilla)
        {
            var azar = new Random(semilla);
            var claves = new int[cantidad];
            for (int i = 0; i < cantidad; i++)
                claves[i] = i * 7 + 1;
            for (int i = cantidad - 1; i > 0; i--)
            {
                int j = azar.Next(i + 1);
                int auxiliar = claves[i];
                claves[i] = claves[j];
                claves[j] = auxiliar;
            }
            return claves;
        }

        private static int[] Aleatorios(int cantidad, int semilla)
        {
            var azar = new Random(semilla);
            var datos = new int[cantidad];
            for (int i = 0; i < cantidad; i++)
                datos[i] = azar.Next(0, 100000);
            return datos;
        }

        private static void AfirmarArreglosIguales(int[] esperado, int[] obtenido)
        {
            Afirmar.Igual(esperado.Length, obtenido.Length);
            for (int i = 0; i < esperado.Length; i++)
            {
                if (esperado[i] != obtenido[i])
                    throw new FalloPruebaException("Difieren en la posición " + i + ": " + esperado[i] + " contra " + obtenido[i] + ".");
            }
        }

        private static GrafoPonderado GrafoBase()
        {
            var grafo = new GrafoPonderado();
            for (int i = 0; i < 4; i++)
                grafo.AgregarNodo("N" + i, TipoNodo.Acopio);
            grafo.AgregarArista(0, 1, 4);
            grafo.AgregarArista(0, 2, 1);
            grafo.AgregarArista(2, 1, 2);
            grafo.AgregarArista(1, 3, 1);
            grafo.AgregarArista(2, 3, 5);
            return grafo;
        }

        private static void PruebasPila(List<ResultadoPrueba> r)
        {
            Ejecutar(r, "Pila", "Unitaria", "Desapilar devuelve los elementos en orden LIFO", () =>
            {
                var pila = new PilaEnlazada<int>();
                pila.Apilar(1);
                pila.Apilar(2);
                pila.Apilar(3);
                Afirmar.Igual(3, pila.Desapilar());
                Afirmar.Igual(2, pila.Desapilar());
                Afirmar.Igual(1, pila.Desapilar());
                Afirmar.Verdadero(pila.EstaVacia, "La pila debía quedar vacía.");
            });

            Ejecutar(r, "Pila", "Borde", "Desapilar en una pila vacía lanza PilaVaciaException", () =>
            {
                Afirmar.Lanza<PilaVaciaException>(() => new PilaEnlazada<int>().Desapilar());
            });

            Ejecutar(r, "Pila", "Borde", "Consultar la cima de una pila vacía lanza PilaVaciaException", () =>
            {
                Afirmar.Lanza<PilaVaciaException>(() => new PilaEnlazada<int>().Cima());
            });

            Ejecutar(r, "Pila", "Unitaria", "Cima no retira el elemento y Cantidad se mantiene", () =>
            {
                var pila = new PilaEnlazada<int>();
                pila.Apilar(7);
                Afirmar.Igual(7, pila.Cima());
                Afirmar.Igual(1, pila.Cantidad);
            });
        }

        private static void PruebasColaPrioridad(List<ResultadoPrueba> r)
        {
            Ejecutar(r, "Cola de prioridad", "Unitaria", "Los pedidos express salen antes que los estándar", () =>
            {
                var cola = new ColaPrioridad<Pedido>(Pedido.CompararParaDespacho);
                cola.Encolar(NuevoPedido(1, TipoServicio.Estandar, 1, 5));
                cola.Encolar(NuevoPedido(2, TipoServicio.Express, 2, 5));
                cola.Encolar(NuevoPedido(3, TipoServicio.Estandar, 3, 5));
                cola.Encolar(NuevoPedido(4, TipoServicio.Express, 4, 5));
                Afirmar.Igual(2, cola.Desencolar().Guia);
                Afirmar.Igual(4, cola.Desencolar().Guia);
                Afirmar.Igual(1, cola.Desencolar().Guia);
                Afirmar.Igual(3, cola.Desencolar().Guia);
            });

            Ejecutar(r, "Cola de prioridad", "Unitaria", "Con igual servicio se respeta el orden de llegada", () =>
            {
                var cola = new ColaPrioridad<Pedido>(Pedido.CompararParaDespacho);
                cola.Encolar(NuevoPedido(3, TipoServicio.Estandar, 3, 5));
                cola.Encolar(NuevoPedido(1, TipoServicio.Estandar, 1, 5));
                cola.Encolar(NuevoPedido(2, TipoServicio.Estandar, 2, 5));
                Afirmar.Igual(1, cola.Desencolar().Guia);
                Afirmar.Igual(2, cola.Desencolar().Guia);
                Afirmar.Igual(3, cola.Desencolar().Guia);
            });

            Ejecutar(r, "Cola de prioridad", "Borde", "Desencolar en una cola vacía lanza ColaVaciaException", () =>
            {
                Afirmar.Lanza<ColaVaciaException>(() => new ColaPrioridad<int>((a, b) => a.CompareTo(b)).Desencolar());
            });

            Ejecutar(r, "Cola de prioridad", "Unitaria", "Mil enteros aleatorios salen en orden ascendente", () =>
            {
                var cola = new ColaPrioridad<int>((a, b) => a.CompareTo(b), 2);
                foreach (int valor in Aleatorios(1000, 5))
                    cola.Encolar(valor);

                int anterior = int.MinValue;
                while (!cola.EstaVacia)
                {
                    int actual = cola.Desencolar();
                    Afirmar.Verdadero(actual >= anterior, "Salió " + actual + " después de " + anterior + ".");
                    anterior = actual;
                }
            });

            Ejecutar(r, "Cola de prioridad", "Unitaria", "Remover un elemento intermedio conserva la propiedad del montículo", () =>
            {
                var cola = new ColaPrioridad<int>((a, b) => a.CompareTo(b));
                for (int i = 20; i >= 1; i--)
                    cola.Encolar(i);

                Afirmar.Verdadero(cola.Remover(x => x == 7), "Debía encontrar el 7.");
                Afirmar.Igual(19, cola.Cantidad);

                int esperado = 1;
                while (!cola.EstaVacia)
                {
                    if (esperado == 7)
                        esperado++;
                    Afirmar.Igual(esperado, cola.Desencolar());
                    esperado++;
                }
            });

            Ejecutar(r, "Cola de prioridad", "Borde", "Remover un elemento inexistente devuelve falso", () =>
            {
                var cola = new ColaPrioridad<int>((a, b) => a.CompareTo(b));
                cola.Encolar(1);
                Afirmar.Verdadero(!cola.Remover(x => x == 99), "No debía encontrar el 99.");
                Afirmar.Igual(1, cola.Cantidad);
            });
        }

        private static void PruebasColaCircular(List<ResultadoPrueba> r)
        {
            Ejecutar(r, "Buffer circular", "Unitaria", "Conserva el orden FIFO al dar la vuelta al arreglo", () =>
            {
                var buffer = new ColaCircular<int>(3);
                buffer.Encolar(1);
                buffer.Encolar(2);
                buffer.Encolar(3);
                Afirmar.Igual(1, buffer.Desencolar());
                buffer.Encolar(4);
                Afirmar.Igual(2, buffer.Desencolar());
                Afirmar.Igual(3, buffer.Desencolar());
                Afirmar.Igual(4, buffer.Desencolar());
            });

            Ejecutar(r, "Buffer circular", "Borde", "Encolar con el buffer lleno lanza BufferLlenoException", () =>
            {
                var buffer = new ColaCircular<int>(2);
                buffer.Encolar(1);
                buffer.Encolar(2);
                Afirmar.Lanza<BufferLlenoException>(() => buffer.Encolar(3));
            });

            Ejecutar(r, "Buffer circular", "Borde", "Desencolar con el buffer vacío lanza ColaVaciaException", () =>
            {
                Afirmar.Lanza<ColaVaciaException>(() => new ColaCircular<int>(2).Desencolar());
            });

            Ejecutar(r, "Buffer circular", "Unitaria", "InsertarAlFrente restaura el orden original", () =>
            {
                var buffer = new ColaCircular<int>(4);
                buffer.Encolar(2);
                buffer.Encolar(3);
                buffer.InsertarAlFrente(1);
                Afirmar.Igual(1, buffer.Desencolar());
                Afirmar.Igual(2, buffer.Desencolar());
                Afirmar.Igual(3, buffer.Desencolar());
            });

            Ejecutar(r, "Buffer circular", "Unitaria", "Remover un elemento intermedio recorre los siguientes", () =>
            {
                var buffer = new ColaCircular<int>(5);
                for (int i = 1; i <= 4; i++)
                    buffer.Encolar(i);
                Afirmar.Verdadero(buffer.Remover(x => x == 2), "Debía encontrar el 2.");
                int[] contenido = buffer.ToArray();
                Afirmar.Igual(3, contenido.Length);
                Afirmar.Igual(1, contenido[0]);
                Afirmar.Igual(3, contenido[1]);
                Afirmar.Igual(4, contenido[2]);
            });
        }

        private static void PruebasArbol(List<ResultadoPrueba> r)
        {
            Ejecutar(r, "ABB", "Unitaria", "Inserta y encuentra claves; una clave ausente devuelve falso", () =>
            {
                var arbol = new ArbolBinarioBusqueda<string>();
                arbol.Insertar(50, "a");
                arbol.Insertar(30, "b");
                arbol.Insertar(70, "c");
                string valor;
                Afirmar.Verdadero(arbol.TryBuscar(30, out valor), "No encontró la clave 30.");
                Afirmar.Igual("b", valor);
                Afirmar.Verdadero(!arbol.TryBuscar(99, out valor), "Encontró una clave que no existe.");
            });

            Ejecutar(r, "ABB", "Borde", "Insertar una clave duplicada lanza ClaveDuplicadaException", () =>
            {
                var arbol = new ArbolBinarioBusqueda<int>();
                arbol.Insertar(10, 1);
                Afirmar.Lanza<ClaveDuplicadaException>(() => arbol.Insertar(10, 2));
            });

            Ejecutar(r, "ABB", "Unitaria", "Eliminar hoja, nodo con un hijo y nodo con dos hijos", () =>
            {
                var arbol = new ArbolBinarioBusqueda<int>();
                int[] claves = { 50, 30, 70, 20, 40, 60, 80 };
                foreach (int clave in claves)
                    arbol.Insertar(clave, clave);

                Afirmar.Verdadero(arbol.Eliminar(20), "No eliminó la hoja 20.");
                Afirmar.Verdadero(arbol.Eliminar(30), "No eliminó el nodo con un hijo 30.");
                Afirmar.Verdadero(arbol.Eliminar(50), "No eliminó la raíz con dos hijos.");
                Afirmar.Igual(4, arbol.Cantidad);

                int valor;
                foreach (int presente in new[] { 40, 60, 70, 80 })
                    Afirmar.Verdadero(arbol.TryBuscar(presente, out valor), "Debía seguir existiendo " + presente + ".");
                foreach (int ausente in new[] { 20, 30, 50 })
                    Afirmar.Verdadero(!arbol.TryBuscar(ausente, out valor), "No debía existir " + ausente + ".");
            });

            Ejecutar(r, "ABB", "Borde", "Eliminar una clave inexistente devuelve falso y la altura de un árbol vacío es 0", () =>
            {
                var arbol = new ArbolBinarioBusqueda<int>();
                Afirmar.Igual(0, arbol.Altura());
                Afirmar.Verdadero(!arbol.Eliminar(5), "No debía eliminar nada.");
            });

            Ejecutar(r, "ABB", "Unitaria", "El recorrido inorden entrega los valores ordenados", () =>
            {
                var arbol = new ArbolBinarioBusqueda<int>();
                foreach (int clave in new[] { 5, 3, 8, 1, 4 })
                    arbol.Insertar(clave, clave);
                AfirmarArreglosIguales(new[] { 1, 3, 4, 5, 8 }, arbol.ObtenerInorden());
            });
        }

        private static void PruebasHash(List<ResultadoPrueba> r)
        {
            Ejecutar(r, "Tabla hash", "Unitaria", "Inserta, busca y elimina claves", () =>
            {
                var tabla = new TablaHash<string>();
                tabla.Insertar(1001, "uno");
                tabla.Insertar(1002, "dos");
                string valor;
                Afirmar.Verdadero(tabla.TryBuscar(1002, out valor), "No encontró 1002.");
                Afirmar.Igual("dos", valor);
                Afirmar.Verdadero(tabla.Eliminar(1001), "No eliminó 1001.");
                Afirmar.Verdadero(!tabla.TryBuscar(1001, out valor), "1001 debía haber desaparecido.");
                Afirmar.Verdadero(!tabla.Eliminar(1001), "Eliminar dos veces debía devolver falso.");
            });

            Ejecutar(r, "Tabla hash", "Borde", "Con capacidad mínima y 100 claves hay colisiones, crecimiento y todas se recuperan", () =>
            {
                var tabla = new TablaHash<int>(4);
                for (int i = 1; i <= 100; i++)
                    tabla.Insertar(i, i * 2);

                Afirmar.Igual(100, tabla.Cantidad);
                Afirmar.Verdadero(tabla.Capacidad > 4, "La tabla debía haber crecido.");
                for (int i = 1; i <= 100; i++)
                {
                    int valor;
                    Afirmar.Verdadero(tabla.TryBuscar(i, out valor), "No encontró la clave " + i + ".");
                    Afirmar.Igual(i * 2, valor);
                }
            });

            Ejecutar(r, "Tabla hash", "Borde", "Insertar una clave duplicada lanza ClaveDuplicadaException", () =>
            {
                var tabla = new TablaHash<int>();
                tabla.Insertar(5, 1);
                Afirmar.Lanza<ClaveDuplicadaException>(() => tabla.Insertar(5, 2));
            });
        }

        private static void PruebasGrafo(List<ResultadoPrueba> r)
        {
            Ejecutar(r, "Grafo y Dijkstra", "Unitaria", "Distancias mínimas y camino reconstruido en un grafo conocido", () =>
            {
                ResultadoDijkstra resultado = GrafoBase().CalcularRutasMinimas(0);
                Afirmar.Cercano(0, resultado.Distancias[0]);
                Afirmar.Cercano(3, resultado.Distancias[1]);
                Afirmar.Cercano(1, resultado.Distancias[2]);
                Afirmar.Cercano(4, resultado.Distancias[3]);

                List<int> camino = resultado.ObtenerCamino(3);
                Afirmar.Igual(4, camino.Count);
                Afirmar.Igual(0, camino[0]);
                Afirmar.Igual(2, camino[1]);
                Afirmar.Igual(1, camino[2]);
                Afirmar.Igual(3, camino[3]);
            });

            Ejecutar(r, "Grafo y Dijkstra", "Borde", "Un nodo desconectado queda en infinito y no tiene ruta", () =>
            {
                var grafo = new GrafoPonderado();
                grafo.AgregarNodo("A", TipoNodo.Almacen);
                grafo.AgregarNodo("B", TipoNodo.Domicilio);
                grafo.AgregarNodo("C", TipoNodo.Domicilio);
                grafo.AgregarArista(0, 1, 2);

                ResultadoDijkstra resultado = grafo.CalcularRutasMinimas(0);
                Afirmar.Verdadero(double.IsPositiveInfinity(resultado.Distancias[2]), "El nodo C debía ser inalcanzable.");
                Afirmar.Lanza<RutaInexistenteException>(() => resultado.ObtenerCamino(2));
            });

            Ejecutar(r, "Grafo y Dijkstra", "Borde", "Los pesos cero o negativos y los lazos se rechazan", () =>
            {
                GrafoPonderado grafo = GrafoBase();
                Afirmar.Lanza<ValidacionException>(() => grafo.AgregarArista(0, 3, -3));
                Afirmar.Lanza<ValidacionException>(() => grafo.AgregarArista(0, 3, 0));
                Afirmar.Lanza<ValidacionException>(() => grafo.AgregarArista(1, 1, 5));
            });

            Ejecutar(r, "Grafo y Dijkstra", "Unitaria", "Actualizar el peso de una vía cambia la ruta óptima", () =>
            {
                GrafoPonderado grafo = GrafoBase();
                Afirmar.Verdadero(grafo.ActualizarPeso(2, 1, 10), "La vía 2-1 debía existir.");

                ResultadoDijkstra resultado = grafo.CalcularRutasMinimas(0);
                Afirmar.Cercano(5, resultado.Distancias[3]);
                List<int> camino = resultado.ObtenerCamino(3);
                Afirmar.Igual(3, camino.Count);
                Afirmar.Igual(1, camino[1]);
            });

            Ejecutar(r, "Grafo y Dijkstra", "Borde", "Cerrar una vía deja sin ruta al nodo que quedó aislado", () =>
            {
                var grafo = new GrafoPonderado();
                for (int i = 0; i < 3; i++)
                    grafo.AgregarNodo("N" + i, TipoNodo.Acopio);
                grafo.AgregarArista(0, 1, 2);
                grafo.AgregarArista(1, 2, 3);
                Afirmar.Cercano(5, grafo.CalcularRutasMinimas(0).Distancias[2]);

                Afirmar.Verdadero(grafo.EliminarArista(1, 2), "La vía debía existir.");
                Afirmar.Verdadero(double.IsPositiveInfinity(grafo.CalcularRutasMinimas(0).Distancias[2]), "El nodo 2 debía quedar aislado.");
            });

            Ejecutar(r, "Grafo y Dijkstra", "Borde", "Un nodo origen inexistente lanza ArgumentOutOfRangeException", () =>
            {
                Afirmar.Lanza<ArgumentOutOfRangeException>(() => GrafoBase().CalcularRutasMinimas(99));
            });

            Ejecutar(r, "Grafo y Dijkstra", "Borde", "El grafo crece dinámicamente al agregar 100 nodos", () =>
            {
                var grafo = new GrafoPonderado(2);
                for (int i = 0; i < 100; i++)
                    grafo.AgregarNodo("N" + i, TipoNodo.Domicilio);
                for (int i = 0; i < 99; i++)
                    grafo.AgregarArista(i, i + 1, 1);

                Afirmar.Igual(100, grafo.CantidadNodos);
                Afirmar.Cercano(99, grafo.CalcularRutasMinimas(0).Distancias[99]);
            });

            Ejecutar(r, "Grafo y Dijkstra", "Integración", "En la red de demostración solo el Rancho El Sauz queda sin ruta desde el almacén", () =>
            {
                var sistema = new SistemaLogistico();
                ResultadoDijkstra resultado = sistema.Red.CalcularRutasMinimas(SistemaLogistico.NodoAlmacenCentral);
                for (int nodo = 1; nodo <= 12; nodo++)
                    Afirmar.Verdadero(resultado.HayRuta(nodo), "El nodo " + nodo + " debía ser alcanzable.");
                Afirmar.Verdadero(!resultado.HayRuta(13), "El nodo 13 debía estar aislado.");
            });
        }

        private static void PruebasOrdenamiento(List<ResultadoPrueba> r)
        {
            Ejecutar(r, "Ordenamiento", "Unitaria", "QuickSort coincide con Array.Sort en 5,000 enteros aleatorios", () =>
            {
                int[] datos = Aleatorios(5000, 11);
                int[] esperado = (int[])datos.Clone();
                Array.Sort(esperado);
                Ordenamiento.QuickSort(datos, (a, b) => a.CompareTo(b));
                AfirmarArreglosIguales(esperado, datos);
            });

            Ejecutar(r, "Ordenamiento", "Borde", "QuickSort resiste datos ya ordenados e invertidos (20,000)", () =>
            {
                var ordenado = new int[20000];
                var invertido = new int[20000];
                for (int i = 0; i < ordenado.Length; i++)
                {
                    ordenado[i] = i;
                    invertido[i] = ordenado.Length - i;
                }
                Ordenamiento.QuickSort(ordenado, (a, b) => a.CompareTo(b));
                Ordenamiento.QuickSort(invertido, (a, b) => a.CompareTo(b));
                for (int i = 1; i < ordenado.Length; i++)
                {
                    Afirmar.Verdadero(ordenado[i - 1] <= ordenado[i], "El arreglo ordenado se desordenó.");
                    Afirmar.Verdadero(invertido[i - 1] <= invertido[i], "El arreglo invertido no quedó ordenado.");
                }
            });

            Ejecutar(r, "Ordenamiento", "Borde", "QuickSort con 50,000 elementos iguales termina sin degradarse", () =>
            {
                var iguales = new int[50000];
                for (int i = 0; i < iguales.Length; i++)
                    iguales[i] = 7;
                Ordenamiento.QuickSort(iguales, (a, b) => a.CompareTo(b));
                Afirmar.Igual(7, iguales[25000]);
            });

            Ejecutar(r, "Ordenamiento", "Borde", "QuickSort acepta arreglos vacíos y de un elemento", () =>
            {
                Ordenamiento.QuickSort(new int[0], (a, b) => a.CompareTo(b));
                var unico = new[] { 9 };
                Ordenamiento.QuickSort(unico, (a, b) => a.CompareTo(b));
                Afirmar.Igual(9, unico[0]);
            });

            Ejecutar(r, "Ordenamiento", "Unitaria", "MergeSort coincide con Array.Sort en 5,000 enteros aleatorios", () =>
            {
                int[] datos = Aleatorios(5000, 12);
                int[] esperado = (int[])datos.Clone();
                Array.Sort(esperado);
                Ordenamiento.MergeSort(datos, (a, b) => a.CompareTo(b));
                AfirmarArreglosIguales(esperado, datos);
            });

            Ejecutar(r, "Ordenamiento", "Unitaria", "Inserción coincide con Array.Sort en 500 enteros", () =>
            {
                int[] datos = Aleatorios(500, 13);
                int[] esperado = (int[])datos.Clone();
                Array.Sort(esperado);
                Ordenamiento.InsertionSort(datos, (a, b) => a.CompareTo(b));
                AfirmarArreglosIguales(esperado, datos);
            });

            Ejecutar(r, "Ordenamiento", "Unitaria", "QuickSort ordena paquetes por peso con un comparador propio", () =>
            {
                double[] pesos = { 30, 5, 12, 1, 20 };
                var pedidos = new Pedido[pesos.Length];
                for (int i = 0; i < pesos.Length; i++)
                    pedidos[i] = NuevoPedido(i + 1, TipoServicio.Estandar, i + 1, pesos[i]);

                Ordenamiento.QuickSort(pedidos, (a, b) => a.Paquete.PesoKg.CompareTo(b.Paquete.PesoKg));
                double[] esperado = { 1, 5, 12, 20, 30 };
                for (int i = 0; i < esperado.Length; i++)
                    Afirmar.Cercano(esperado[i], pedidos[i].Paquete.PesoKg);
            });
        }

        private static void PruebasIntegracion(List<ResultadoPrueba> r)
        {
            Ejecutar(r, "Sistema", "Integración", "Registrar un pedido lo coloca en el buffer y en ambos índices", () =>
            {
                var sistema = new SistemaLogistico();
                Pedido pedido = Registrar(sistema, 0, 10, TipoServicio.Estandar);
                Afirmar.Igual(1, sistema.BufferRecepcion.Cantidad);

                int comparaciones;
                Afirmar.Verdadero(sistema.BuscarEnArbol(pedido.Guia, out comparaciones) != null, "El ABB no lo encontró.");
                Afirmar.Verdadero(sistema.BuscarEnHash(pedido.Guia, out comparaciones) != null, "La tabla hash no lo encontró.");
                Afirmar.Verdadero(sistema.BuscarSecuencial(pedido.Guia, out comparaciones) != null, "La búsqueda secuencial no lo encontró.");
            });

            Ejecutar(r, "Sistema", "Integración", "Datos inválidos lanzan ValidacionException y no alteran el sistema", () =>
            {
                var sistema = new SistemaLogistico();
                Afirmar.Lanza<ValidacionException>(() => Registrar(sistema, 0, 0, TipoServicio.Express));
                Afirmar.Lanza<ValidacionException>(() => sistema.RegistrarPedido(sistema.Clientes[0], "X", 5, 123, TipoServicio.Express));
                Afirmar.Lanza<ValidacionException>(() => sistema.RegistrarPedido(sistema.Clientes[0], "  ", 5, 20185, TipoServicio.Express));
                Afirmar.Lanza<ValidacionException>(() => sistema.RegistrarPedido(null, "X", 5, 20185, TipoServicio.Express));
                Afirmar.Igual(0, sistema.Pedidos.Count);
                Afirmar.Igual(0, sistema.BufferRecepcion.Cantidad);
            });

            Ejecutar(r, "Sistema", "Borde", "Al llenarse el buffer se lanza BufferLlenoException y el estado sigue consistente", () =>
            {
                var sistema = new SistemaLogistico();
                for (int i = 0; i < SistemaLogistico.CapacidadBuffer; i++)
                    Registrar(sistema, i % 9, 2, TipoServicio.Estandar);

                Afirmar.Lanza<BufferLlenoException>(() => Registrar(sistema, 0, 2, TipoServicio.Estandar));
                Afirmar.Igual(SistemaLogistico.CapacidadBuffer, sistema.Pedidos.Count);
                Afirmar.Igual(SistemaLogistico.CapacidadBuffer, sistema.IndiceHash.Cantidad);
                Afirmar.Igual(SistemaLogistico.CapacidadBuffer, sistema.IndiceArbol.Cantidad);
            });

            Ejecutar(r, "Sistema", "Integración", "Al procesar el buffer el pedido express queda al frente de la cola de despacho", () =>
            {
                var sistema = new SistemaLogistico();
                Registrar(sistema, 0, 10, TipoServicio.Estandar);
                Registrar(sistema, 1, 10, TipoServicio.Express);
                Registrar(sistema, 2, 10, TipoServicio.Estandar);
                Afirmar.Igual(3, sistema.ProcesarBuffer());
                Afirmar.Igual(1002, sistema.ColaDespacho.Frente().Guia);
                Afirmar.Verdadero(sistema.BufferRecepcion.EstaVacia, "El buffer debía quedar vacío.");
            });

            Ejecutar(r, "Sistema", "Integración", "La carga del vehículo respeta la capacidad y la prioridad", () =>
            {
                var sistema = new SistemaLogistico();
                Registrar(sistema, 0, 25, TipoServicio.Estandar);
                Registrar(sistema, 1, 20, TipoServicio.Estandar);
                sistema.ProcesarBuffer();

                ResultadoCarga resultado = sistema.CargarVehiculo(sistema.Flota[0]);
                Afirmar.Igual(1, resultado.Cargados.Count);
                Afirmar.Igual(1, sistema.ColaDespacho.Cantidad);
                Afirmar.Cercano(25, sistema.Flota[0].CargaActual);
            });

            Ejecutar(r, "Sistema", "Integración", "Deshacer un despacho devuelve el pedido a la cola y descarga el vehículo", () =>
            {
                var sistema = new SistemaLogistico();
                Pedido pedido = Registrar(sistema, 0, 25, TipoServicio.Estandar);
                sistema.ProcesarBuffer();
                sistema.CargarVehiculo(sistema.Flota[0]);
                Afirmar.Igual(EstadoPedido.Cargado, pedido.Estado);

                string mensaje;
                Afirmar.Verdadero(sistema.DeshacerUltimaOperacion(out mensaje), "El despacho debía ser reversible.");
                Afirmar.Igual(EstadoPedido.EnCola, pedido.Estado);
                Afirmar.Igual(1, sistema.ColaDespacho.Cantidad);
                Afirmar.Cercano(0, sistema.Flota[0].CargaActual);
            });

            Ejecutar(r, "Sistema", "Integración", "Deshacer dos encolados regresa los pedidos al buffer en su orden original", () =>
            {
                var sistema = new SistemaLogistico();
                Registrar(sistema, 0, 5, TipoServicio.Estandar);
                Registrar(sistema, 1, 5, TipoServicio.Estandar);
                sistema.ProcesarBuffer();

                string mensaje;
                sistema.DeshacerUltimaOperacion(out mensaje);
                sistema.DeshacerUltimaOperacion(out mensaje);

                Pedido[] enBuffer = sistema.BufferRecepcion.ToArray();
                Afirmar.Igual(2, enBuffer.Length);
                Afirmar.Igual(1001, enBuffer[0].Guia);
                Afirmar.Igual(1002, enBuffer[1].Guia);
                Afirmar.Igual(0, sistema.ColaDespacho.Cantidad);
            });

            Ejecutar(r, "Sistema", "Borde", "Deshacer con la pila de auditoría vacía lanza PilaVaciaException", () =>
            {
                var sistema = new SistemaLogistico();
                Afirmar.Lanza<PilaVaciaException>(() =>
                {
                    string mensaje;
                    sistema.DeshacerUltimaOperacion(out mensaje);
                });
            });

            Ejecutar(r, "Sistema", "Integración", "Cancelar un pedido lo retira del buffer, de la lista y de los índices", () =>
            {
                var sistema = new SistemaLogistico();
                Pedido pedido = Registrar(sistema, 0, 5, TipoServicio.Express);
                sistema.CancelarPedido(pedido.Guia);

                int comparaciones;
                Afirmar.Verdadero(sistema.BuscarEnArbol(pedido.Guia, out comparaciones) == null, "Seguía en el ABB.");
                Afirmar.Verdadero(sistema.BuscarEnHash(pedido.Guia, out comparaciones) == null, "Seguía en la tabla hash.");
                Afirmar.Igual(0, sistema.Pedidos.Count);
                Afirmar.Verdadero(sistema.BufferRecepcion.EstaVacia, "Seguía en el buffer.");

                string mensaje;
                Afirmar.Verdadero(!sistema.DeshacerUltimaOperacion(out mensaje), "La cancelación no debía ser reversible.");
            });

            Ejecutar(r, "Sistema", "Borde", "No se puede cancelar un pedido que ya está cargado en un vehículo", () =>
            {
                var sistema = new SistemaLogistico();
                Pedido pedido = Registrar(sistema, 0, 5, TipoServicio.Estandar);
                sistema.ProcesarBuffer();
                sistema.CargarVehiculo(sistema.Flota[1]);
                Afirmar.Lanza<ValidacionException>(() => sistema.CancelarPedido(pedido.Guia));
            });

            Ejecutar(r, "Sistema", "Integración", "La hoja de ruta calcula 12 km hasta Col. Centro y omite el destino aislado", () =>
            {
                var sistema = new SistemaLogistico();
                Registrar(sistema, 0, 10, TipoServicio.Express);
                Registrar(sistema, 8, 1, TipoServicio.Estandar);
                sistema.ProcesarBuffer();
                Vehiculo camioneta = sistema.Flota[1];
                sistema.CargarVehiculo(camioneta);

                HojaRuta hoja = PlanificadorRutas.Generar(sistema.Red, SistemaLogistico.NodoAlmacenCentral, camioneta);
                Afirmar.Igual(1, hoja.Tramos.Count);
                Afirmar.Igual(1, hoja.NoAlcanzables.Count);
                Afirmar.Cercano(12, hoja.DistanciaTotal);

                List<int> camino = hoja.Tramos[0].Camino;
                Afirmar.Igual(3, camino.Count);
                Afirmar.Igual(0, camino[0]);
                Afirmar.Igual(1, camino[1]);
                Afirmar.Igual(5, camino[2]);
            });
        }

        private static void PruebasEstres(List<ResultadoPrueba> r)
        {
            Ejecutar(r, "Estrés", "Estrés", "ABB y tabla hash recuperan 50,000 claves aleatorias", () =>
            {
                int[] claves = ClavesBarajadas(50000, 21);
                var arbol = new ArbolBinarioBusqueda<int>();
                var tabla = new TablaHash<int>();
                foreach (int clave in claves)
                {
                    arbol.Insertar(clave, clave);
                    tabla.Insertar(clave, clave);
                }

                foreach (int clave in claves)
                {
                    int valorArbol;
                    int valorTabla;
                    Afirmar.Verdadero(arbol.TryBuscar(clave, out valorArbol), "El ABB perdió la clave " + clave + ".");
                    Afirmar.Verdadero(tabla.TryBuscar(clave, out valorTabla), "La tabla perdió la clave " + clave + ".");
                }
                Afirmar.Igual(50000, arbol.Cantidad);
                Afirmar.Igual(50000, tabla.Cantidad);
            });

            Ejecutar(r, "Estrés", "Estrés", "La cola de prioridad con 50,000 elementos los entrega ordenados", () =>
            {
                var cola = new ColaPrioridad<int>((a, b) => a.CompareTo(b));
                foreach (int valor in Aleatorios(50000, 31))
                    cola.Encolar(valor);

                int anterior = int.MinValue;
                while (!cola.EstaVacia)
                {
                    int actual = cola.Desencolar();
                    Afirmar.Verdadero(actual >= anterior, "Orden incorrecto en la cola.");
                    anterior = actual;
                }
            });

            Ejecutar(r, "Estrés", "Estrés", "La pila soporta 100,000 apilados y desapilados", () =>
            {
                var pila = new PilaEnlazada<int>();
                for (int i = 0; i < 100000; i++)
                    pila.Apilar(i);
                Afirmar.Igual(100000, pila.Cantidad);
                for (int i = 99999; i >= 0; i--)
                    Afirmar.Igual(i, pila.Desapilar());
                Afirmar.Verdadero(pila.EstaVacia, "La pila debía quedar vacía.");
            });
        }
    }
}

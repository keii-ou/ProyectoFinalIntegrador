using System;
using System.Collections.Generic;
using LogisticaEnvios.Estructuras;
using LogisticaEnvios.Excepciones;
using LogisticaEnvios.Modelos;

namespace LogisticaEnvios.Servicios
{
    public class SistemaLogistico
    {
        public const int CapacidadBuffer = 30;
        public const int NodoAlmacenCentral = 0;

        private int siguienteGuia = 1001;
        private int secuencia = 1;

        public ColaCircular<Pedido> BufferRecepcion { get; }
        public ColaPrioridad<Pedido> ColaDespacho { get; }
        public PilaEnlazada<RegistroAuditoria> Auditoria { get; }
        public ArbolBinarioBusqueda<Pedido> IndiceArbol { get; }
        public TablaHash<Pedido> IndiceHash { get; }
        public GrafoPonderado Red { get; }
        public List<Cliente> Clientes { get; }
        public List<Vehiculo> Flota { get; }
        public List<Pedido> Pedidos { get; }

        public static SistemaLogistico Actual { get; private set; } = new SistemaLogistico();

        public SistemaLogistico()
        {
            BufferRecepcion = new ColaCircular<Pedido>(CapacidadBuffer);
            ColaDespacho = new ColaPrioridad<Pedido>(Pedido.CompararParaDespacho);
            Auditoria = new PilaEnlazada<RegistroAuditoria>();
            IndiceArbol = new ArbolBinarioBusqueda<Pedido>();
            IndiceHash = new TablaHash<Pedido>();
            Red = new GrafoPonderado();
            Clientes = new List<Cliente>();
            Flota = new List<Vehiculo>();
            Pedidos = new List<Pedido>();

            CargarRedDemostracion();
            CargarClientes();
            CargarFlota();
        }

        public static void Reiniciar()
        {
            Actual = new SistemaLogistico();
        }

        public Pedido RegistrarPedido(Cliente cliente, string descripcion, double pesoKg, int codigoPostal, TipoServicio servicio)
        {
            if (cliente == null)
                throw new ValidacionException("Selecciona un cliente.");

            // si algo falla antes de tocar los índices, el sistema queda igual que antes
            var paquete = new Paquete(siguienteGuia, descripcion, pesoKg, codigoPostal, servicio);
            var pedido = new Pedido(paquete, cliente, secuencia);
            BufferRecepcion.Encolar(pedido);

            Pedidos.Add(pedido);
            IndiceArbol.Insertar(pedido.Guia, pedido);
            IndiceHash.Insertar(pedido.Guia, pedido);
            siguienteGuia++;
            secuencia++;

            Auditoria.Apilar(new RegistroAuditoria(TipoAccion.Registro, pedido, 0, "Pedido registrado en el buffer de recepción"));
            return pedido;
        }

        public Pedido ProcesarSiguienteDelBuffer()
        {
            Pedido pedido = BufferRecepcion.Desencolar();
            pedido.Estado = EstadoPedido.EnCola;
            ColaDespacho.Encolar(pedido);
            Auditoria.Apilar(new RegistroAuditoria(TipoAccion.Encolado, pedido, 0,
                "Pasa a la cola de despacho (" + pedido.Paquete.Servicio + ")"));
            return pedido;
        }

        public int ProcesarBuffer()
        {
            int procesados = 0;
            while (!BufferRecepcion.EstaVacia)
            {
                ProcesarSiguienteDelBuffer();
                procesados++;
            }
            return procesados;
        }

        public ResultadoCarga CargarVehiculo(Vehiculo vehiculo)
        {
            if (vehiculo == null)
                throw new ValidacionException("Selecciona un vehículo.");

            var resultado = new ResultadoCarga();
            while (!ColaDespacho.EstaVacia)
            {
                Pedido siguiente = ColaDespacho.Frente();
                if (!vehiculo.PuedeCargar(siguiente))
                {
                    // se respeta la prioridad: no se salta al siguiente aunque este sí cupiera
                    resultado.Motivo = "El siguiente pedido (guía " + siguiente.Guia + ", "
                        + siguiente.Paquete.PesoKg.ToString("0.##") + " kg) no cabe en los "
                        + vehiculo.Disponible.ToString("0.##") + " kg disponibles.";
                    return resultado;
                }

                ColaDespacho.Desencolar();
                vehiculo.Cargar(siguiente);
                siguiente.Estado = EstadoPedido.Cargado;
                Auditoria.Apilar(new RegistroAuditoria(TipoAccion.Despacho, siguiente, vehiculo.Id,
                    "Cargado en " + vehiculo.Nombre));
                resultado.Cargados.Add(siguiente);
            }

            resultado.Motivo = "La cola de despacho quedó vacía.";
            return resultado;
        }

        public int EntregarCarga(Vehiculo vehiculo)
        {
            if (vehiculo == null)
                throw new ValidacionException("Selecciona un vehículo.");

            var pedidos = new List<Pedido>(vehiculo.Carga);
            foreach (Pedido pedido in pedidos)
            {
                pedido.Estado = EstadoPedido.Entregado;
                Auditoria.Apilar(new RegistroAuditoria(TipoAccion.Entrega, pedido, vehiculo.Id,
                    "Entregado en " + pedido.Cliente.Nombre));
            }
            vehiculo.Vaciar();
            return pedidos.Count;
        }

        public void CancelarPedido(int guia)
        {
            Pedido pedido;
            if (!IndiceHash.TryBuscar(guia, out pedido))
                throw new ValidacionException("No existe un pedido con la guía " + guia + ".");
            if (pedido.Estado == EstadoPedido.Cargado || pedido.Estado == EstadoPedido.Entregado)
                throw new ValidacionException("Solo se pueden cancelar pedidos que aún no han sido cargados a un vehículo.");

            if (pedido.Estado == EstadoPedido.Recibido)
                BufferRecepcion.Remover(p => p.Guia == guia);
            else
                ColaDespacho.Remover(p => p.Guia == guia);

            Pedidos.Remove(pedido);
            IndiceArbol.Eliminar(guia);
            IndiceHash.Eliminar(guia);
            Auditoria.Apilar(new RegistroAuditoria(TipoAccion.Cancelacion, pedido, 0, "Pedido cancelado y retirado de los índices"));
        }

        public bool DeshacerUltimaOperacion(out string mensaje)
        {
            if (Auditoria.EstaVacia)
                throw new PilaVaciaException();

            RegistroAuditoria ultimo = Auditoria.Cima();
            if (!ultimo.EsReversible)
            {
                mensaje = "La última operación (" + ultimo.Accion + ", guía " + ultimo.Pedido.Guia + ") no es reversible.";
                return false;
            }

            Auditoria.Desapilar();
            Pedido pedido = ultimo.Pedido;

            switch (ultimo.Accion)
            {
                case TipoAccion.Registro:
                    BufferRecepcion.Remover(p => p.Guia == pedido.Guia);
                    Pedidos.Remove(pedido);
                    IndiceArbol.Eliminar(pedido.Guia);
                    IndiceHash.Eliminar(pedido.Guia);
                    mensaje = "Se revirtió el registro de la guía " + pedido.Guia + ".";
                    break;

                case TipoAccion.Encolado:
                    ColaDespacho.Remover(p => p.Guia == pedido.Guia);
                    pedido.Estado = EstadoPedido.Recibido;
                    BufferRecepcion.InsertarAlFrente(pedido);
                    mensaje = "La guía " + pedido.Guia + " regresó al buffer de recepción.";
                    break;

                default:
                    Vehiculo vehiculo = BuscarVehiculo(ultimo.VehiculoId);
                    if (vehiculo != null)
                        vehiculo.Descargar(pedido);
                    pedido.Estado = EstadoPedido.EnCola;
                    ColaDespacho.Encolar(pedido);
                    mensaje = "La guía " + pedido.Guia + " se descargó y volvió a la cola de despacho.";
                    break;
            }
            return true;
        }

        public Pedido BuscarEnArbol(int guia, out int comparaciones)
        {
            Pedido pedido;
            IndiceArbol.TryBuscar(guia, out pedido, out comparaciones);
            return pedido;
        }

        public Pedido BuscarEnHash(int guia, out int comparaciones)
        {
            Pedido pedido;
            IndiceHash.TryBuscar(guia, out pedido, out comparaciones);
            return pedido;
        }

        public Pedido BuscarSecuencial(int guia, out int comparaciones)
        {
            comparaciones = 0;
            for (int i = 0; i < Pedidos.Count; i++)
            {
                comparaciones++;
                if (Pedidos[i].Guia == guia)
                    return Pedidos[i];
            }
            return null;
        }

        public Vehiculo BuscarVehiculo(int id)
        {
            foreach (Vehiculo vehiculo in Flota)
            {
                if (vehiculo.Id == id)
                    return vehiculo;
            }
            return null;
        }

        public int GenerarPedidosDemo(int cantidad, Random azar)
        {
            string[] descripciones =
            {
                "Documentos", "Caja de libros", "Refacciones", "Ropa",
                "Equipo electrónico", "Medicamentos", "Alimentos no perecederos", "Herramientas"
            };

            int creados = 0;
            for (int i = 0; i < cantidad; i++)
            {
                if (BufferRecepcion.EstaLlena)
                    break;

                Cliente cliente = Clientes[azar.Next(Clientes.Count)];
                double peso = Math.Round(0.5 + azar.NextDouble() * 59.5, 1);
                TipoServicio servicio = azar.Next(100) < 35 ? TipoServicio.Express : TipoServicio.Estandar;
                RegistrarPedido(cliente, descripciones[azar.Next(descripciones.Length)], peso, cliente.CodigoPostal, servicio);
                creados++;
            }
            return creados;
        }

        private void CargarRedDemostracion()
        {
            Red.AgregarNodo("Almacén Central", TipoNodo.Almacen);
            Red.AgregarNodo("Acopio Norte", TipoNodo.Acopio);
            Red.AgregarNodo("Acopio Sur", TipoNodo.Acopio);
            Red.AgregarNodo("Acopio Oriente", TipoNodo.Acopio);
            Red.AgregarNodo("Acopio Poniente", TipoNodo.Acopio);
            Red.AgregarNodo("Col. Centro", TipoNodo.Domicilio);
            Red.AgregarNodo("Col. Reforma", TipoNodo.Domicilio);
            Red.AgregarNodo("Lomas del Valle", TipoNodo.Domicilio);
            Red.AgregarNodo("Jardines", TipoNodo.Domicilio);
            Red.AgregarNodo("Zona Industrial", TipoNodo.Domicilio);
            Red.AgregarNodo("Col. Americana", TipoNodo.Domicilio);
            Red.AgregarNodo("Residencial Sur", TipoNodo.Domicilio);
            Red.AgregarNodo("Villas del Río", TipoNodo.Domicilio);
            Red.AgregarNodo("Rancho El Sauz", TipoNodo.Domicilio);

            Red.AgregarArista(0, 1, 8);
            Red.AgregarArista(0, 2, 10);
            Red.AgregarArista(0, 3, 7);
            Red.AgregarArista(0, 4, 9);
            Red.AgregarArista(1, 4, 12);
            Red.AgregarArista(1, 5, 4);
            Red.AgregarArista(1, 6, 6);
            Red.AgregarArista(2, 3, 11);
            Red.AgregarArista(2, 11, 5);
            Red.AgregarArista(2, 12, 7);
            Red.AgregarArista(3, 5, 9);
            Red.AgregarArista(3, 8, 6);
            Red.AgregarArista(3, 9, 5);
            Red.AgregarArista(4, 6, 8);
            Red.AgregarArista(4, 7, 5);
            Red.AgregarArista(4, 10, 6);
            Red.AgregarArista(5, 6, 3);
            Red.AgregarArista(5, 8, 4);
            Red.AgregarArista(6, 7, 5);
            Red.AgregarArista(7, 10, 4);
            Red.AgregarArista(8, 9, 3);
            Red.AgregarArista(9, 12, 8);
            Red.AgregarArista(10, 11, 15);
            Red.AgregarArista(11, 12, 3);
        }

        private void CargarClientes()
        {
            string[] nombres =
            {
                "Ana López", "Carlos Ruiz", "Mariana Torres", "Luis Hernández", "Sofía Ramírez",
                "Jorge Castillo", "Paola Vega", "Ricardo Salas", "Elena Márquez"
            };

            // el cliente i vive en el nodo 5 + i (los domicilios de la red)
            for (int i = 0; i < nombres.Length; i++)
            {
                int nodo = 5 + i;
                string direccion = "Calle " + (i + 1) + " #" + (100 + i * 17) + ", " + Red.ObtenerNodo(nodo).Nombre;
                Clientes.Add(new Cliente(i + 1, nombres[i], direccion, nodo, 20000 + nodo * 37));
            }
        }

        private void CargarFlota()
        {
            Flota.Add(new Vehiculo(1, "Moto Express", 40));
            Flota.Add(new Vehiculo(2, "Camioneta", 300));
            Flota.Add(new Vehiculo(3, "Camión", 1500));
        }
    }
}

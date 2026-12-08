using System.Collections.Generic;
using LogisticaEnvios.Excepciones;

namespace LogisticaEnvios.Modelos
{
    public class Vehiculo
    {
        private readonly List<Pedido> carga = new List<Pedido>();

        public int Id { get; }
        public string Nombre { get; }
        public double CapacidadKg { get; }

        public IReadOnlyList<Pedido> Carga
        {
            get { return carga; }
        }

        public double CargaActual
        {
            get
            {
                double total = 0;
                foreach (Pedido pedido in carga)
                    total += pedido.Paquete.PesoKg;
                return total;
            }
        }

        public double Disponible
        {
            get { return CapacidadKg - CargaActual; }
        }

        public Vehiculo(int id, string nombre, double capacidadKg)
        {
            Id = id;
            Nombre = nombre;
            CapacidadKg = capacidadKg;
        }

        public bool PuedeCargar(Pedido pedido)
        {
            return pedido.Paquete.PesoKg <= Disponible + 0.000001;
        }

        public void Cargar(Pedido pedido)
        {
            if (!PuedeCargar(pedido))
                throw new CapacidadVehiculoException(Nombre, pedido.Guia);
            carga.Add(pedido);
        }

        public bool Descargar(Pedido pedido)
        {
            return carga.Remove(pedido);
        }

        public void Vaciar()
        {
            carga.Clear();
        }

        public override string ToString()
        {
            return Nombre + " (" + CapacidadKg.ToString("0") + " kg)";
        }
    }
}

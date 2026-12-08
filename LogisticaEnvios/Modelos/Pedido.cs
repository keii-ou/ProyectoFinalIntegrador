using System;

namespace LogisticaEnvios.Modelos
{
    public class Pedido
    {
        public Paquete Paquete { get; }
        public Cliente Cliente { get; }
        public int Secuencia { get; }
        public DateTime FechaRegistro { get; }
        public EstadoPedido Estado { get; set; }

        public int Guia
        {
            get { return Paquete.Guia; }
        }

        public Pedido(Paquete paquete, Cliente cliente, int secuencia)
        {
            Paquete = paquete;
            Cliente = cliente;
            Secuencia = secuencia;
            FechaRegistro = DateTime.Now;
            Estado = EstadoPedido.Recibido;
        }

        // Express (1) sale antes que estándar (2); si empatan, gana el que llegó primero
        public static int CompararParaDespacho(Pedido a, Pedido b)
        {
            int porServicio = ((int)a.Paquete.Servicio).CompareTo((int)b.Paquete.Servicio);
            if (porServicio != 0)
                return porServicio;
            return a.Secuencia.CompareTo(b.Secuencia);
        }
    }
}

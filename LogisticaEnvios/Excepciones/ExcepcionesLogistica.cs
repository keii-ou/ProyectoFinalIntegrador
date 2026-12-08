using System;

namespace LogisticaEnvios.Excepciones
{
    public class ValidacionException : Exception
    {
        public ValidacionException(string mensaje) : base(mensaje)
        {
        }
    }

    public class ColaVaciaException : InvalidOperationException
    {
        public ColaVaciaException() : base("La cola no contiene elementos.")
        {
        }
    }

    public class PilaVaciaException : InvalidOperationException
    {
        public PilaVaciaException() : base("La pila no contiene elementos.")
        {
        }
    }

    public class BufferLlenoException : InvalidOperationException
    {
        public BufferLlenoException(int capacidad)
            : base("El buffer de recepción está lleno (capacidad: " + capacidad + ").")
        {
        }
    }

    public class ClaveDuplicadaException : InvalidOperationException
    {
        public ClaveDuplicadaException(int clave)
            : base("Ya existe un elemento con la clave " + clave + ".")
        {
        }
    }

    public class RutaInexistenteException : InvalidOperationException
    {
        public RutaInexistenteException(int origen, int destino)
            : base("No existe ruta entre el nodo " + origen + " y el nodo " + destino + ".")
        {
        }
    }

    public class CapacidadVehiculoException : InvalidOperationException
    {
        public CapacidadVehiculoException(string vehiculo, int guia)
            : base("El paquete con guía " + guia + " excede la capacidad disponible de " + vehiculo + ".")
        {
        }
    }
}

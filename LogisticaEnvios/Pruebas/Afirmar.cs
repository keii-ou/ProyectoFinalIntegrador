using System;

namespace LogisticaEnvios.Pruebas
{
    public class FalloPruebaException : Exception
    {
        public FalloPruebaException(string mensaje) : base(mensaje)
        {
        }
    }

    public static class Afirmar
    {
        public static void Verdadero(bool condicion, string mensaje)
        {
            if (!condicion)
                throw new FalloPruebaException(mensaje);
        }

        public static void Igual<T>(T esperado, T obtenido)
        {
            if (!object.Equals(esperado, obtenido))
                throw new FalloPruebaException("Se esperaba " + esperado + " y se obtuvo " + obtenido + ".");
        }

        public static void Cercano(double esperado, double obtenido)
        {
            if (Math.Abs(esperado - obtenido) > 0.0001)
                throw new FalloPruebaException("Se esperaba " + esperado + " y se obtuvo " + obtenido + ".");
        }

        public static void Lanza<TExcepcion>(Action accion) where TExcepcion : Exception
        {
            try
            {
                accion();
            }
            catch (TExcepcion)
            {
                return;
            }
            catch (Exception ex)
            {
                throw new FalloPruebaException("Se esperaba " + typeof(TExcepcion).Name + " pero se lanzó " + ex.GetType().Name + ".");
            }
            throw new FalloPruebaException("Se esperaba " + typeof(TExcepcion).Name + " y no se lanzó ninguna excepción.");
        }
    }
}

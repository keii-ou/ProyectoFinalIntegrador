namespace LogisticaEnvios.Modelos
{
    public enum TipoServicio
    {
        Express = 1,
        Estandar = 2
    }

    public enum EstadoPedido
    {
        Recibido,
        EnCola,
        Cargado,
        Entregado
    }

    public enum TipoNodo
    {
        Almacen,
        Acopio,
        Domicilio
    }

    public enum TipoAccion
    {
        Registro,
        Encolado,
        Despacho,
        Entrega,
        Cancelacion
    }
}

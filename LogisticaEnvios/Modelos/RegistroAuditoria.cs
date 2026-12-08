using System;

namespace LogisticaEnvios.Modelos
{
    public class RegistroAuditoria
    {
        public DateTime Fecha { get; }
        public TipoAccion Accion { get; }
        public Pedido Pedido { get; }
        public int VehiculoId { get; }
        public string Detalle { get; }

        public bool EsReversible
        {
            get
            {
                return Accion == TipoAccion.Registro
                    || Accion == TipoAccion.Encolado
                    || Accion == TipoAccion.Despacho;
            }
        }

        public RegistroAuditoria(TipoAccion accion, Pedido pedido, int vehiculoId, string detalle)
        {
            Fecha = DateTime.Now;
            Accion = accion;
            Pedido = pedido;
            VehiculoId = vehiculoId;
            Detalle = detalle;
        }
    }
}

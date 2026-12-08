using System.Collections.Generic;

namespace LogisticaEnvios.Modelos
{
    public class ResultadoCarga
    {
        public List<Pedido> Cargados { get; } = new List<Pedido>();
        public string Motivo { get; set; }
    }
}

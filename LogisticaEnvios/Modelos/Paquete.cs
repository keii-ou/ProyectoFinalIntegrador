using LogisticaEnvios.Excepciones;

namespace LogisticaEnvios.Modelos
{
    public class Paquete
    {
        public int Guia { get; }
        public string Descripcion { get; }
        public double PesoKg { get; }
        public int CodigoPostal { get; }
        public TipoServicio Servicio { get; }

        public Paquete(int guia, string descripcion, double pesoKg, int codigoPostal, TipoServicio servicio)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ValidacionException("La descripción del paquete es obligatoria.");
            if (double.IsNaN(pesoKg) || pesoKg <= 0 || pesoKg > 500)
                throw new ValidacionException("El peso debe ser mayor a 0 y de máximo 500 kg.");
            if (codigoPostal < 10000 || codigoPostal > 99999)
                throw new ValidacionException("El código postal debe tener 5 dígitos.");

            Guia = guia;
            Descripcion = descripcion.Trim();
            PesoKg = pesoKg;
            CodigoPostal = codigoPostal;
            Servicio = servicio;
        }
    }
}

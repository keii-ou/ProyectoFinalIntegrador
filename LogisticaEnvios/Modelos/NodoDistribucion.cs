namespace LogisticaEnvios.Modelos
{
    public class NodoDistribucion
    {
        public int Id { get; }
        public string Nombre { get; }
        public TipoNodo Tipo { get; }

        public NodoDistribucion(int id, string nombre, TipoNodo tipo)
        {
            Id = id;
            Nombre = nombre;
            Tipo = tipo;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}

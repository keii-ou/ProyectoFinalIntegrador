namespace LogisticaEnvios.Modelos
{
    public class Cliente
    {
        public int Id { get; }
        public string Nombre { get; }
        public string Direccion { get; }
        public int NodoId { get; }
        public int CodigoPostal { get; }

        public Cliente(int id, string nombre, string direccion, int nodoId, int codigoPostal)
        {
            Id = id;
            Nombre = nombre;
            Direccion = direccion;
            NodoId = nodoId;
            CodigoPostal = codigoPostal;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}

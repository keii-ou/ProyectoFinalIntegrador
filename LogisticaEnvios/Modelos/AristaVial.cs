namespace LogisticaEnvios.Modelos
{
    public class AristaVial
    {
        public int Origen { get; }
        public int Destino { get; }
        public double Peso { get; set; }
        public AristaVial Siguiente { get; set; }

        public AristaVial(int origen, int destino, double peso, AristaVial siguiente)
        {
            Origen = origen;
            Destino = destino;
            Peso = peso;
            Siguiente = siguiente;
        }
    }
}

namespace SistemaEntrenamientos
{
    public class Entrenamiento
    {
        public double Distancia { get; set; }
        public string Tiempo { get; set; }

        public Entrenamiento(double distancia, string tiempo)
        {
            Distancia = distancia;
            Tiempo = tiempo;
        }
    }
}
using System.Collections.Generic;

namespace SistemaEntrenamientos
{
    public class Usuario
    {
        public string Correo { get; private set; }
        private string Password { get; set; }
        private List<Entrenamiento> misEntrenamientos;

        public Usuario(string correo, string password)
        {
            Correo = correo;
            Password = password;
            misEntrenamientos = new List<Entrenamiento>();
        }

        public bool ValidarPassword(string pwd) => Password == pwd;

        public void AgregarEntrenamiento(double distancia, string tiempo) 
        {
            misEntrenamientos.Add(new Entrenamiento(distancia, tiempo));
        }

        public List<Entrenamiento> ObtenerEntrenamientos() => misEntrenamientos;

        public void LimpiarHistorial() => misEntrenamientos.Clear();
    }
}
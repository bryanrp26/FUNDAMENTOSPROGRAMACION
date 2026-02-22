using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaEntrenamientos
{
    class Program
    {
        private static List<Usuario> usuariosRegistrados = new List<Usuario>();

        static void Main(string[] args)
        {
            string opcion = "";
            while (opcion != "3")
            {
                Console.WriteLine("\n--- SISTEMA DE ENTRENAMIENTOS ---");
                Console.WriteLine("1. Registrar usuario");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione opción: ");
                opcion = Console.ReadLine();

                if (opcion == "1") Registrar();
                else if (opcion == "2") Login();
            }
        }

        static void Registrar()
        {
            Console.Write("Correo: ");
            string correo = Console.ReadLine();
            if (usuariosRegistrados.Any(u => u.Correo == correo))
                Console.WriteLine("Error: El usuario ya existe.");
            else
            {
                Console.Write("Password: ");
                string pwd = Console.ReadLine();
                usuariosRegistrados.Add(new Usuario(correo, pwd));
                Console.WriteLine("Registrado con éxito.");
            }
        }

        static void Login()
        {
            Console.Write("Correo: ");
            string correo = Console.ReadLine();
            Console.Write("Password: ");
            string pwd = Console.ReadLine();

            Usuario user = usuariosRegistrados.FirstOrDefault(u => u.Correo == correo && u.ValidarPassword(pwd));
            if (user != null) MenuSesion(user);
            else Console.WriteLine("Login fallido.");
        }

        static void MenuSesion(Usuario user)
        {
            string op = "";
            while (op != "4")
            {
                Console.WriteLine($"\n[Sesión activa: {user.Correo}]");
                Console.WriteLine("1. Registrar Entrenamiento\n2. Ver Historial\n3. Vaciar Todo\n4. Cerrar Sesión");
                op = Console.ReadLine();

                switch (op)
                {
                    case "1":
                        Console.Write("Distancia (km): ");
                        double d = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Tiempo (ejemplo = 20min): ");
                        string t = Console.ReadLine();
                        user.AgregarEntrenamiento(d, t);
                        break;
                    case "2":
                        var lista = user.ObtenerEntrenamientos();
                        if (lista.Count == 0) Console.WriteLine("No hay marcas.");
                        else lista.ForEach(e => Console.WriteLine($"- {e.Distancia}km en {e.Tiempo}"));
                        break;
                    case "3":
                        user.LimpiarHistorial();
                        Console.WriteLine("Historial borrado.");
                        break;
                }
            }
        }
    }
}
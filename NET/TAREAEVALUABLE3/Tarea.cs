using System;

namespace SistemaGestorTareas
{
    public class Tarea
    {
        private static int _contadorId = 1;
        public int Id { get; private set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public TipoTarea Tipo { get; set; }
        public bool EsPrioritaria { get; set; }

        // Constructor para tareas nuevas
        public Tarea(string nombre, string descripcion, TipoTarea tipo, bool prioridad)
        {
            Id = _contadorId++;
            Nombre = nombre;
            Descripcion = descripcion;
            Tipo = tipo;
            EsPrioritaria = prioridad;
        }

        // Constructor para tareas importadas (mantiene el ID original)
        public Tarea(int id, string nombre, string descripcion, TipoTarea tipo, bool prioridad)
        {
            Id = id;
            if (id >= _contadorId) _contadorId = id + 1;
            Nombre = nombre;
            Descripcion = descripcion;
            Tipo = tipo;
            EsPrioritaria = prioridad;
        }

        // Cómo se muestra la tarea (Incluye la descripción)
        public override string ToString()
        {
            string prioridadEtiqueta = EsPrioritaria ? "[!!! ALTA !!!]" : "[ Normal ]";
            return "--------------------------------------------------\n" +
                   $"ID: {Id:D3} | {prioridadEtiqueta} | Tipo: {Tipo}\n" +
                   $"NOMBRE: {Nombre}\n" +
                   $"DESCRIPCIÓN: {Descripcion}\n" +
                   "--------------------------------------------------";
        }

        // Formato para guardar en el archivo de texto
        public string FormatoArchivo() => $"{Id};{Nombre};{Descripcion};{Tipo};{EsPrioritaria}";
    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SistemaGestorTareas
{
    public class GestorTareas
    {
        private List<Tarea> tareas = new List<Tarea>();
        private const string RutaArchivo = "tareas.txt";

        public void AgregarTarea(string n, string d, TipoTarea t, bool p) 
        {
            tareas.Add(new Tarea(n, d, t, p));
        }

        public List<Tarea> ObtenerPorTipo(TipoTarea tipo) 
        {
            return tareas.Where(tarea => tarea.Tipo == tipo).ToList();
        }

        public bool EliminarTarea(int id) 
        {
            return tareas.RemoveAll(t => t.Id == id) > 0;
        }

        public void Exportar()
        {
            try {
                using (StreamWriter sw = new StreamWriter(RutaArchivo)) {
                    foreach (var t in tareas) sw.WriteLine(t.FormatoArchivo());
                }
            } catch (Exception ex) {
                throw new Exception("Error al escribir en el disco: " + ex.Message);
            }
        }

        public void Importar()
        {
            if (!File.Exists(RutaArchivo)) return;

            try {
                tareas.Clear();
                string[] lineas = File.ReadAllLines(RutaArchivo);
                foreach (string linea in lineas) {
                    if (string.IsNullOrWhiteSpace(linea)) continue;
                    var c = linea.Split(';');
                    tareas.Add(new Tarea(int.Parse(c[0]), c[1], c[2], (TipoTarea)Enum.Parse(typeof(TipoTarea), c[3]), bool.Parse(c[4])));
                }
            } catch {
                throw new Exception("El archivo tareas.txt está dañado o tiene un formato incorrecto.");
            }
        }
    }
}
using System;

namespace SistemaGestorTareas
{
    class Program
    {
        static void Main(string[] args)
        {
            GestorTareas gestor = new GestorTareas();
            bool appActiva = true;

            while (appActiva)
            {
                try {
                    Console.WriteLine("\n==== GESTOR DE TAREAS ====");
                    Console.WriteLine("1. Crear Tarea");
                    Console.WriteLine("2. Buscar por Tipo (Muestra Descripción)");
                    Console.WriteLine("3. Eliminar Tarea");
                    Console.WriteLine("4. Exportar a tareas.txt");
                    Console.WriteLine("5. Importar desde tareas.txt");
                    Console.WriteLine("6. Salir");
                    Console.Write("Seleccione una opción: \n");
                    
                    string opcion = Console.ReadLine();

                    switch (opcion) {
                        case "1":
                            Console.Write("Nombre: "); string nom = Console.ReadLine();
                            Console.Write("Descripción: "); string des = Console.ReadLine();
                            Console.Write("Tipo (0:Persona, 1:Trabajo, 2:Ocio): ");
                            int tipoInt = int.Parse(Console.ReadLine());
                            Console.Write("¿Es prioridad? (escribe 'true' o 'false'): ");
                            bool prio = bool.Parse(Console.ReadLine());
                            
                            gestor.AgregarTarea(nom, des, (TipoTarea)tipoInt, prio);
                            Console.WriteLine("Tarea guardada en lista.");
                            break;

                        case "2":
                            Console.Write("Tipo a buscar (0:Persona, 1:Trabajo, 2:Ocio): ");
                            TipoTarea tipoBusqueda = (TipoTarea)int.Parse(Console.ReadLine());
                            var resultados = gestor.ObtenerPorTipo(tipoBusqueda);
                            
                            if (resultados.Count > 0) {
                                Console.WriteLine($"\n--- Tareas de tipo {tipoBusqueda} ---");
                                resultados.ForEach(t => Console.WriteLine(t));
                            } else {
                                Console.WriteLine("No hay tareas de ese tipo.");
                            }
                            break;

                        case "3":
                            Console.Write("ID de la tarea a eliminar: ");
                            int idParaBorrar = int.Parse(Console.ReadLine());
                            bool borrado = gestor.EliminarTarea(idParaBorrar);
                            Console.WriteLine(borrado ? "Tarea eliminada." : "ID no encontrado.");
                            break;

                        case "4":
    // 1. Verificar si hay algo que exportar
    // (Tendrías que añadir un método 'ContarTareas' en el gestor o una propiedad)
    
                        gestor.Exportar();
                            
                            // 2. Mostrar la ruta completa para que el usuario sepa dónde buscar
                            string rutaCompleta = Path.GetFullPath("tareas.txt");
                            Console.WriteLine("\n==========================================");
                            Console.WriteLine("¡EXPORTACIÓN EXITOSA!");
                            Console.WriteLine($"El archivo se encuentra en:");
                            Console.WriteLine(rutaCompleta);
                            Console.WriteLine("==========================================");
                            break;

                        case "5":
                            gestor.Importar();
                            Console.WriteLine("Datos importados con éxito.");
                            break;

                        case "6":
                            appActiva = false;
                            break;

                        default:
                            Console.WriteLine("Opción inválida.");
                            break;
                    }
                }
                catch (FormatException) {
                    Console.WriteLine("\n[ERROR] El dato ingresado no tiene el formato correcto (ej: letras donde van números).");
                }
                catch (Exception ex) {
                    Console.WriteLine($"\n[AVISO] {ex.Message}");
                }
            }
        }
    }
}
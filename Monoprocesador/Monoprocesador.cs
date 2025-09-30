
namespace Monoprocesador
{
    public class Monoprocesador
    {
        private List<Tarea> cola_tareas;

        public Monoprocesador()
        {
            cola_tareas = new List<Tarea>();
        }

        public void AgregarTarea(Tarea tarea)
        {
            cola_tareas.Add(tarea);
            Console.WriteLine($"Tarea '{tarea.Nombre}' agregada a la cola.");
        }

        public void EjecutarTareas()
        {
            if (cola_tareas.Count == 0)
            {
                Console.WriteLine("No hay tareas en la cola para ejecutar.");
                return;
            }

            Console.WriteLine("\n========================================");
            Console.WriteLine("INICIANDO LAS TAREAS");
            Console.WriteLine("========================================\n");

            foreach (Tarea tarea in cola_tareas)
            {
                tarea.Ejecutar();
            }

            Console.WriteLine("========================================");
            Console.WriteLine("TODAS LAS TAREAS HAN SIDO COMPLETADAS");
            Console.WriteLine("========================================");

            // Cuando termina las tareas la cola se limpia 
            cola_tareas.Clear();
        }

        public void MostrarColaTareas()
        {
            Console.WriteLine("\n--- Tareas en cola ---");
            if (cola_tareas.Count == 0)
            {
                Console.WriteLine("La cola está vacía.");
            }
            else
            {
                for (int i = 0; i < cola_tareas.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {cola_tareas[i].Nombre} - {cola_tareas[i].Duracion}s");
                }
            }
            Console.WriteLine();
        }
    }

}

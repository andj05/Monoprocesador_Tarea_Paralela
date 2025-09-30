
namespace Monoprocesador
{
    public class Tarea
    {
        public string Nombre { get; set; }
        public int Duracion { get; set; }

        public Tarea(string nombre, int duracion)
        {
            Nombre = nombre;
            Duracion = duracion;
        }

        public void Ejecutar()
        {
            Console.WriteLine($"[INICIO] Ejecutando tarea: {Nombre}");
            Console.WriteLine($"Duración estimada: {Duracion} segundos");

            // Simula el tiempo de ejecución
            Thread.Sleep(Duracion * 1000);

            Console.WriteLine($"[FIN] Tarea '{Nombre}' completada.\n");
        }
    }
}

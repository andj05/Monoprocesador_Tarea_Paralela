using Monoprocesador;

class Program
{
    static void Main(string[] args)
    {
        Monoprocesador.Monoprocesador monoprocesador = new Monoprocesador.Monoprocesador();
        bool continuar = true;

        Console.WriteLine("===========================================");
        Console.WriteLine("SIMULACIÓN DE MONOPROCESADOR");
        Console.WriteLine("===========================================\n");

        while (continuar)
        {
            Console.WriteLine("Opciones:");
            Console.WriteLine("1. Agregar tarea");
            Console.WriteLine("2. Ver cola de tareas");
            Console.WriteLine("3. Ejecutar todas las tareas");
            Console.WriteLine("4. Salir");
            Console.Write("\nSeleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.Write("\nIngrese el nombre de la tarea: ");
                    string nombre = Console.ReadLine();

                    Console.Write("Ingrese la duración en segundos: ");
                    int duracion;

                    while (!int.TryParse(Console.ReadLine(), out duracion) || duracion <= 0)
                    {
                        Console.Write("Por favor ingrese un número válido mayor a 0: ");
                    }

                    Tarea nuevaTarea = new Tarea(nombre, duracion);
                    monoprocesador.AgregarTarea(nuevaTarea);
                    Console.WriteLine();
                    break;

                case "2":
                    monoprocesador.MostrarColaTareas();
                    break;

                case "3":
                    monoprocesador.EjecutarTareas();
                    Console.WriteLine();
                    break;

                case "4":
                    continuar = false;
                    Console.WriteLine("\nCerrando simulación...");
                    break;

                default:
                    Console.WriteLine("\nOpción no válida. Intente nuevamente.\n");
                    break;
            }
        }
    }
}


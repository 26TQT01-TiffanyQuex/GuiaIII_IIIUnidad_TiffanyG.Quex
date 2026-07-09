internal class Program
{
    string[,] estudiantes = new string[10, 3];
    private static void Main(string[] args)
    {
      
        Console.WriteLine("Nombre: Tiffany G. Quex" + "\nGrado: IV C" + "\nClave: 12" + "\nActividad1");

        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("===== MENÚ ======");
            Console.WriteLine("1. Registrar");
            Console.WriteLine("2. Mostrar");
            Console.WriteLine("3. Actualizar");
            Console.WriteLine("4. Eliminar");
            Console.WriteLine("5. Salir");
            Console.WriteLine("Seleccione una opción");
            opcion = Convert.ToInt32(Console.ReadLine());

            //Método para escoger un opción del menú 
            switch (opcion)
            {
                case 1:
                    Console.Clear();
                    Console.WriteLine("=== REGISTRAR ESTUDIANTES ===");
                    Registrar();
                    Pausa();
                    break;

                case 2:
                    Console.Clear();
                    Console.WriteLine("=== MOSTRAR ESTUDIANTES ===");
                    MostrarE();
                    break;

                case 3:
                    Console.Clear();
                    Console.WriteLine("=== ACTUALIZAR ESTUDIANTES ===");
                    Actualizar();
                    Pausa();
                    break;

                case 4:
                    Console.Clear();
                    Console.WriteLine("=== ELIMINAR ESTUDIANTES ===");
                    Eliminar();
                    Pausa();
                    break;

                case 5:
                    Console.WriteLine("Saliendo del sistema...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    Pausa();
                    break;
            }
        } while (opcion != 5);
    }
    //Método para registrar
    static void Registrar()
    {
        string[,] estudiantes = new string[10, 3];
        bool registrado = false;
        for (int i = 0; i < 3; i++)
        {
            if (string.IsNullOrEmpty(estudiantes[i, 0]))
            {
                Console.Write("Código: ");
                estudiantes[i, 0] = Console.ReadLine();

                Console.Write("Nombre: ");
                estudiantes[i, 1] = Console.ReadLine();

                Console.Write("Edad: ");
                estudiantes[i, 1] = Console.ReadLine();

                Console.Write("\nEstudiante registrado!!");
                registrado = true;
                break;
            }
        }
        if (!registrado)
        {
            Console.WriteLine("\nLa matriz está llena");
        }
    }
    //Metodo mostrar
    static void MostrarE()
    {
        string[,] estudiantes = new string[10, 3];
        Console.WriteLine("\nCODIGO\tNOMBRE\tEDAD");
        Console.WriteLine("------------------------");

        for (int i = 0; i < 10; i++)
        {
            if (!string.IsNullOrEmpty(estudiantes[i, 0]))
            {
                Console.WriteLine(estudiantes[i, 0] + "\t" +
                    estudiantes[i, 1] + "\t" + estudiantes[2, i]);
            }
        }
    }// Método Actualizar
    static void Actualizar()
    {
        string[,] estudiantes = new string[10, 3];
        string codigo;
        bool encontrado = false;
        Console.Write("Código a buscar: ");
        codigo = Console.ReadLine();
        for (int i = 0; i < 10; i++)
        {
            if (estudiantes[i, 0] == codigo)
            {
                Console.Write("Nuevo nombre: ");
                estudiantes[i, 1] = Console.ReadLine();
                Console.Write("Nueva edad: ");
                estudiantes[i, 2] = Console.ReadLine();
                Console.WriteLine("\nRegistro actualizado.");
                encontrado = true;
                break;
            }
        }
        if (!encontrado)
        {
            Console.WriteLine("\nCódigo no encontrado.");
        }
    }

    //Metodo Eliminar
    static void Eliminar()
    {
        string[,] estudiantes = new string[10, 3];
        string codigo;
        bool encontrado = false;
        Console.Write("Código a eliminar: ");
        codigo = Console.ReadLine();
        for (int i = 0; i < 10; i++)
        {
            if (estudiantes[i, 0] == codigo)
            {
                estudiantes[i, 0] = "";
                estudiantes[i, 1] = "";
                estudiantes[i, 2] = "";
                Console.WriteLine("\nRegistro eliminado.");
                encontrado = true;
                break;
            }
        }
        if (!encontrado)
        {
            Console.WriteLine("\nCódigo no encontrado");
        }
    }
   
    //Método Pausa
    static void Pausa()
    {
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}

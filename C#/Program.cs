internal class Program
{
    static string[,] productos = new string[10, 3];
    private static void Main(string[] args)
    {
        int opc;
        Console.WriteLine("Nombre: Tiffany G. Quex\n" + "\nGrado: IV C" + "\nClave: 12" + "\nProblema 1");
        //Menú principal
        do
        {
            Console.WriteLine("\n---------- MENÚ -----------");
            Console.WriteLine("\n1. Registrar producto");
            Console.WriteLine("\n2. Mostrar productos");
            Console.WriteLine("\n3. Actualizar producto");
            Console.WriteLine("\n4. Eliminar producto");
            Console.WriteLine("\n5. Salir");
            opc = Convert.ToInt32(Console.ReadLine());

            switch (opc)
            {
                case 1:
                    Console.Clear();
                    Console.WriteLine("----- REGISTRAR PRODUCTO -----");
                    Registrar();
                    break;
                case 2:
                    Console.Clear();
                    Console.WriteLine("----- MOSTRAR PRODUCTOS -----");
                    Mostrar();
                    break;
                case 3:
                    Console.Clear();
                    Console.WriteLine("----- ACTUALIZAR PRODUCTO -----");
                    actualizar();
                    break;
                case 4:
                    Console.Clear();
                    Console.WriteLine("----- BORRAR PRODUCTO -----");
                    eliminar();
                    break;
                case 5:
                    Console.Clear();
                    Console.WriteLine("----- SALIR DEL SISTEMA -----");
                    salir();
                    break;
            }
        }
        while (opc != 5);
    }
    //Método Registrar
    static void Registrar()
    {
        bool registrado = false;
        for (int i = 0; i < 3; i++)
        {
            if (string.IsNullOrEmpty(productos[i, 0]))
            {
                Console.WriteLine("Código: ");//Primer espacio disponible "0"
                productos[i, 0] = Console.ReadLine();

                Console.WriteLine("Nombre: ");
                productos[i, 1] = Console.ReadLine();

                Console.WriteLine("Cantidad: ");
                productos[i, 2] = Console.ReadLine();

                Console.WriteLine("Estudiante registrado");
                registrado = true;
                break;
            }
        }
        if (!registrado)
        {
            Console.WriteLine("Matriz llena");
        }
    }
    //Método Mostrar
    static void Mostrar()
    {
        Console.WriteLine("\nCÓDIGO\tNOMBRE\tCANTIDAD");
        Console.WriteLine("----------------------------");

        for (int i = 0; i < 10; i++)
        {// i es la fila donde esté el número del producto
            if (!string.IsNullOrEmpty(productos[i, 0]))
            {
                Console.WriteLine(productos[i, 0] + "\t" +
                                  productos[i, 1] + "\t" + productos[i, 2]);
            }
        }
    }//Método actualizar 
    static void actualizar()
    {
        string codigo;
        bool encontrado = false;
        Console.WriteLine("---------- ACTUALIZACIÓN DE PRODUCTO ----------");
        Console.WriteLine("Código a buscar: ");
        codigo = Console.ReadLine();

        for (int i = 0; i < 10; i++)
        {
            if (productos[i, 0] == codigo)//en [i,0] se guardó el código
            {
                Console.WriteLine("Nuevo nombre: ");
                productos[i, 1] = Console.ReadLine();
                Console.WriteLine("Nueva cantidad: ");
                productos[i, 2] = Console.ReadLine();
                Console.WriteLine("\nRegistro actualizado exitosamente");
                encontrado = true;
                break;
            }
        }
        if (!encontrado)
        {
            Console.WriteLine("\nCódigo no encontrado");
        }
    }//Método eliminar
    static void eliminar()
    {
        string codigo;
        bool encontrado = false;//solo define la variable encontrado
        Console.WriteLine("código a eliminar: ");
        codigo = Console.ReadLine();//Lo lee
        for (int i = 0; i < 10; i++)//Recorre las 10 filas para ver si lo encuentra
        {
            if (productos[i, 0] == codigo)//si lo encuentra lo elimina
            {
                productos[i, 0] = "";
                productos[i, 1] = "";
                productos[i, 2] = "";
                Console.WriteLine("\nRegistro eliminado");
                encontrado = true;
                break;
            }
        }
        if (!encontrado) //Si no lo encuentra muestra el mensaje de error
        {
            Console.WriteLine("\nCódigo no encontrado");
        }
    }//Método Salir
    static void pausa()
    {
        Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}
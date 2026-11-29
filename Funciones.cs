
using System;

namespace ProyectoFinal
{
    internal class Funciones
    {
        static string[,] estudiantes = new string[100, 3];
        static int totalEstudiantes = 0;

        // F1: INGRESAR ESTUDIANTE
        public static void IngresarEstudiante()
        {
            Console.WriteLine("\n--- INGRESAR ESTUDIANTE ---");

            if (totalEstudiantes >= 100)
            {
                Console.WriteLine("No hay espacio disponible.");
                return;
            }

            Console.Write("Ingrese codigo: ");
            string codigo = Console.ReadLine() ?? "";

            if (codigo == "")
            {
                Console.WriteLine("El codigo no puede estar vacio.");
                return;
            }

            for (int i = 0; i < totalEstudiantes; i++)
            {
                if (estudiantes[i, 0].Equals(codigo,
                    StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("El codigo ya esta registrado.");
                    return;
                }
            }

            Console.Write("Ingrese nombre: ");
            string nombre = Console.ReadLine() ?? "";

            if (nombre == "")
            {
                Console.WriteLine("El nombre no puede estar vacio.");
                return;
            }

            Console.Write("Ingrese apellido: ");
            string apellido = Console.ReadLine() ?? "";

            if (apellido == "")
            {
                Console.WriteLine("El apellido no puede estar vacio.");
                return;
            }

            estudiantes[totalEstudiantes, 0] = codigo;
            estudiantes[totalEstudiantes, 1] = nombre;
            estudiantes[totalEstudiantes, 2] = apellido;

            totalEstudiantes++;

            Console.WriteLine("Estudiante registrado correctamente.");
        }

        // F2: ELIMINAR ESTUDIANTE
        public static void EliminarEstudiante()
        {
            Console.WriteLine("\n--- ELIMINAR ESTUDIANTE ---");

            Console.Write("Ingrese el codigo: ");
            string codigo = Console.ReadLine() ?? "";

            bool encontrado = false;

            for (int i = 0; i < totalEstudiantes; i++)
            {
                if (estudiantes[i, 0].Equals(codigo,
                    StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < totalEstudiantes - 1; j++)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            estudiantes[j, k] = estudiantes[j + 1, k];
                        }
                    }

                    totalEstudiantes--;
                    encontrado = true;

                    Console.WriteLine("Estudiante eliminado correctamente.");
                    break;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("No se encontro el estudiante.");
            }
        }

        // F3: MOSTRAR ESTUDIANTES
        public static void MostrarEstudiantes()
        {
            Console.WriteLine("\n--- LISTA DE ESTUDIANTES ---");

            if (totalEstudiantes == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
            }
            else
            {
                for (int i = 0; i < totalEstudiantes; i++)
                {
                    Console.WriteLine("----------------------------");
                    Console.WriteLine("Codigo: " + estudiantes[i, 0]);
                    Console.WriteLine("Nombre: " + estudiantes[i, 1]);
                    Console.WriteLine("Apellido: " + estudiantes[i, 2]);
                }

                Console.WriteLine("----------------------------");
                Console.WriteLine("Total: " + totalEstudiantes);
            }
        }

        // F4: MODIFICAR ESTUDIANTE
        public static void ModificarEstudiante()
        {
            Console.WriteLine("\n--- MODIFICAR ESTUDIANTE ---");

            Console.Write("Ingrese el codigo: ");
            string codigo = Console.ReadLine() ?? "";

            bool encontrado = false;

            for (int i = 0; i < totalEstudiantes; i++)
            {
                if (estudiantes[i, 0].Equals(codigo,
                    StringComparison.OrdinalIgnoreCase))
                {
                    encontrado = true;

                    Console.WriteLine("Nombre actual: " + estudiantes[i, 1]);
                    Console.WriteLine("Apellido actual: " + estudiantes[i, 2]);

                    Console.Write("Nuevo nombre: ");
                    string nombre = Console.ReadLine() ?? "";

                    Console.Write("Nuevo apellido: ");
                    string apellido = Console.ReadLine() ?? "";

                    if (nombre == "" || apellido == "")
                    {
                        Console.WriteLine("Los datos no pueden estar vacios.");
                        return;
                    }

                    estudiantes[i, 1] = nombre;
                    estudiantes[i, 2] = apellido;

                    Console.WriteLine("Estudiante modificado correctamente.");
                    break;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("No se encontro el estudiante.");
            }
        }

        // F5: BUSCAR ESTUDIANTE
        public static void BuscarEstudiante()
        {
            Console.WriteLine("\n--- BUSCAR ESTUDIANTE ---");

            Console.Write("Ingrese el codigo: ");
            string codigo = Console.ReadLine() ?? "";

            bool encontrado = false;

            for (int i = 0; i < totalEstudiantes; i++)
            {
                if (estudiantes[i, 0].Equals(codigo,
                    StringComparison.OrdinalIgnoreCase))
                {
                    encontrado = true;

                    Console.WriteLine("\nESTUDIANTE REGISTRADO");
                    Console.WriteLine("Codigo: " + estudiantes[i, 0]);
                    Console.WriteLine("Nombre: " + estudiantes[i, 1]);
                    Console.WriteLine("Apellido: " + estudiantes[i, 2]);
                    break;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("El estudiante no esta registrado.");
            }
        }
    }
}

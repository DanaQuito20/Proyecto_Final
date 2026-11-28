
using System;
using System.Collections.Generic;

namespace ProyectoF
{
    internal class Program
    {
        // Lista general de estudiantes
        static List<string[]> estudiantes = new List<string[]>();

        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("================================");
                Console.WriteLine("     SISTEMA DE ESTUDIANTES");
                Console.WriteLine("================================");
                Console.WriteLine("1. Ingresar estudiante");
                Console.WriteLine("2. Eliminar estudiante");
                Console.WriteLine("3. Mostrar estudiantes");
                Console.WriteLine("4. Salir");
                Console.WriteLine("================================");

                Console.Write("Seleccione una opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                switch (opcion)
                {
                    case 1:
                        IngresarEstudiante();
                        break;

                    case 2:
                        EliminarEstudiante();
                        break;

                    case 3:
                        MostrarEstudiantes();
                        break;

                    case 4:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opcion incorrecta.");
                        break;
                }

                if (opcion != 4)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 4);
        }

        // F1: INGRESAR ESTUDIANTE
        static void IngresarEstudiante()
        {
            string codigo;
            string nombre;
            string apellido;

            Console.WriteLine("\n--- INGRESAR ESTUDIANTE ---");

            Console.Write("Ingrese codigo: ");
            codigo = Console.ReadLine() ?? "";

            // Verificar que el codigo no este vacio
            if (codigo == "")
            {
                Console.WriteLine("El codigo no puede estar vacio.");
                return;
            }

            // Verifica si el codigo ya existe
            foreach (string[] estudiante in estudiantes)
            {
                if (estudiante[0].Equals(codigo,
                    StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("El codigo ya esta registrado.");
                    return;
                }
            }

            Console.Write("Ingrese nombre: ");
            nombre = Console.ReadLine() ?? "";

            if (nombre == "")
            {
                Console.WriteLine("El nombre no puede estar vacio.");
                return;
            }

            Console.Write("Ingrese apellido: ");
            apellido = Console.ReadLine() ?? "";

            if (apellido == "")
            {
                Console.WriteLine("El apellido no puede estar vacio.");
                return;
            }

            string[] estudianteNuevo = { codigo, nombre, apellido };

            estudiantes.Add(estudianteNuevo);

            Console.WriteLine("\nEstudiante registrado correctamente.");
        }

        // F2: ELIMINAR ESTUDIANTE
        static void EliminarEstudiante()
        {
            string codigo;
            bool encontrado = false;

            Console.WriteLine("\n--- ELIMINAR ESTUDIANTE ---");

            Console.Write("Ingrese el codigo del estudiante: ");
            codigo = Console.ReadLine() ?? "";

            for (int i = 0; i < estudiantes.Count; i++)
            {
                if (estudiantes[i][0].Equals(codigo,
                    StringComparison.OrdinalIgnoreCase))
                {
                    estudiantes.RemoveAt(i);
                    encontrado = true;
                    Console.WriteLine("\nEstudiante eliminado correctamente.");
                    break;
                }
            }

            if (encontrado == false)
            {
                Console.WriteLine("\nNo se encontro el estudiante.");
            }
        }

        // F3: MOSTRAR ESTUDIANTES
        static void MostrarEstudiantes()
        {
            Console.WriteLine("\n--- LISTA DE ESTUDIANTES ---");

            if (estudiantes.Count == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
            }
            else
            {
                foreach (string[] estudiante in estudiantes)
                {
                    Console.WriteLine("----------------------------");
                    Console.WriteLine("Codigo: " + estudiante[0]);
                    Console.WriteLine("Nombre: " + estudiante[1]);
                    Console.WriteLine("Apellido: " + estudiante[2]);
                }

                Console.WriteLine("----------------------------");
                Console.WriteLine("Total de estudiantes: "
                    + estudiantes.Count);
            }
        }
    }
}

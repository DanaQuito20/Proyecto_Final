
using System;
using System.Collections.Generic;

namespace ProyectoFinal
{
    internal class Funciones
    {
        // Lista general de estudiantes
        static List<string[]> estudiantes = new List<string[]>();

        // F1: INGRESAR ESTUDIANTE
        public static void IngresarEstudiante()
        {
            string codigo;
            string nombre;
            string apellido;

            Console.WriteLine("\n--- INGRESAR ESTUDIANTE ---");

            Console.Write("Ingrese codigo: ");
            codigo = Console.ReadLine() ?? "";

            if (codigo == "")
            {
                Console.WriteLine("El codigo no puede estar vacio.");
                return;
            }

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
        public static void EliminarEstudiante()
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
        public static void MostrarEstudiantes()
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

        // F4: MODIFICAR ESTUDIANTE
        public static void ModificarEstudiante()
        {
            string codigo;
            bool encontrado = false;

            Console.WriteLine("\n--- MODIFICAR ESTUDIANTE ---");

            Console.Write("Ingrese el codigo del estudiante: ");
            codigo = Console.ReadLine() ?? "";

            for (int i = 0; i < estudiantes.Count; i++)
            {
                if (estudiantes[i][0].Equals(codigo,
                    StringComparison.OrdinalIgnoreCase))
                {
                    encontrado = true;

                    Console.WriteLine("\nEstudiante encontrado.");
                    Console.WriteLine("Nombre actual: " + estudiantes[i][1]);
                    Console.WriteLine("Apellido actual: " + estudiantes[i][2]);

                    Console.Write("\nIngrese el nuevo nombre: ");
                    string nuevoNombre = Console.ReadLine() ?? "";

                    Console.Write("Ingrese el nuevo apellido: ");
                    string nuevoApellido = Console.ReadLine() ?? "";

                    if (nuevoNombre == "" || nuevoApellido == "")
                    {
                        Console.WriteLine("\nLos datos no pueden estar vacios.");
                        return;
                    }

                    estudiantes[i][1] = nuevoNombre;
                    estudiantes[i][2] = nuevoApellido;

                    Console.WriteLine("\nEstudiante modificado correctamente.");
                    break;
                }
            }

            if (encontrado == false)
            {
                Console.WriteLine("\nNo se encontro el estudiante.");
            }
        }

        // F5: BUSCAR ESTUDIANTE
        public static void BuscarEstudiante()
        {
            string codigo;
            bool encontrado = false;

            Console.WriteLine("\n--- BUSCAR ESTUDIANTE ---");

            Console.Write("Ingrese el codigo del estudiante: ");
            codigo = Console.ReadLine() ?? "";

            foreach (string[] estudiante in estudiantes)
            {
                if (estudiante[0].Equals(codigo,
                    StringComparison.OrdinalIgnoreCase))
                {
                    encontrado = true;

                    Console.WriteLine("\nESTUDIANTE REGISTRADO");
                    Console.WriteLine("----------------------------");
                    Console.WriteLine("Codigo: " + estudiante[0]);
                    Console.WriteLine("Nombre: " + estudiante[1]);
                    Console.WriteLine("Apellido: " + estudiante[2]);
                    Console.WriteLine("----------------------------");

                    break;
                }
            }

            if (encontrado == false)
            {
                Console.WriteLine("\nEl estudiante no se encuentra registrado.");
            }
        }
    }
}

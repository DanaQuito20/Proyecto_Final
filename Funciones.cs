using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal
{
    internal class Funciones
    {
        static int[] Codigos = new int[0];
        static string[] Nombres = new string[0];
        static int cantidad = 0;

        public static void IngresarEstudiante()
        {
            string nombre, continuar; int codigo;

            do
            {
                do
                {
                    Console.Write("\nIngrese el nombre completo del estudiante: ");
                    nombre = (Console.ReadLine() ?? "").ToUpper();

                    if (nombre == "") Console.WriteLine("Error. El nombre no puede estar vacío.");
                } while (nombre == "");

                do
                {
                    Console.Write("Ingrese el código del estudiante: N00");
                    if (int.TryParse(Console.ReadLine(), out codigo) && codigo >= 100000 && codigo <= 999999) break;
                    else Console.WriteLine("Error. Ingrese un código válido.");
                } while (true);

                Array.Resize(ref Codigos, Codigos.Length + 1); Codigos[cantidad] = codigo;
                Array.Resize(ref Nombres, Nombres.Length + 1); Nombres[cantidad] = nombre;
                cantidad++;

                Console.WriteLine("¡Estudiante registrado con éxito!");

                do
                {
                    Console.Write("\n¿Desea ingresar otro estudiante? (SI / NO): ");
                    continuar = (Console.ReadLine() ?? "").ToUpper().Trim();

                    if (continuar != "SI" && continuar != "NO") Console.WriteLine("Error. Ingrese solo SI o NO.\n");
                } while (continuar != "SI" && continuar != "NO");
            } while (continuar == "SI");
        }

        public static void MostrarEstudiantes()
        {
            Console.WriteLine("\nPosición\tNombres\t\tCódigos");
            for (int i = 0; i < Nombres.Length; i++)
            {
                Console.WriteLine($"* {i + 1}\t\t* {Nombres[i]}\t\t* {Codigos[i]}");
            }
        }

        public static void EliminarEstudiante(string nombre, int codigo)
        {
            int indiceN = Array.IndexOf(Nombres, nombre); int indiceC = Array.IndexOf(Codigos, codigo); string continuar;

            do
            {
                if (indiceN != -1 && indiceC != -1)
                {
                    for (int i = indiceN; i < Nombres.Length - 1; i++) Nombres[i] = Nombres[i + 1];
                    Array.Resize(ref Nombres, Nombres.Length - 1);
                    for (int i = indiceC; i < Codigos.Length - 1; i++) Codigos[i] = Codigos[i + 1];
                    Array.Resize(ref Codigos, Codigos.Length - 1);
                    cantidad--;
                    Console.WriteLine("¡Estudiante eliminado con éxito!");
                }
                else Console.WriteLine("El estudiante no existe en el arreglo.");

                do
                {
                    Console.Write("\n¿Desea eliminar otro estudiante? (SI / NO): ");
                    continuar = (Console.ReadLine() ?? "").ToUpper().Trim();
                    if (continuar != "SI" && continuar != "NO") Console.WriteLine("Error. Ingrese solo SI o NO.\n");
                } while (continuar != "SI" && continuar != "NO");
            } while (continuar == "SI");
        }

        public static void BuscarEstudiante()
        {
            string nombre; int codigo; string opcion, continuar;

            do
            {
                do
                {
                   Console.Write("¿Desea buscar por nombre o código? (N / C): ");
                   opcion = (Console.ReadLine() ?? "").ToUpper().Trim();
                   if (opcion != "N" && opcion != "C") Console.WriteLine("Error. Ingrese solo N o C.\n");
                } while (opcion != "N" && opcion != "C");

                switch (opcion)
                {
                    case "N":
                        do
                        {
                            Console.Write("\nIngrese el nombre completo del estudiante a buscar: ");
                            nombre = (Console.ReadLine() ?? "").ToUpper();
                            if (nombre == "") Console.WriteLine("Error. El nombre no puede estar vacío.");
                        } while (nombre == "");

                        int indiceN = Array.IndexOf(Nombres, nombre);
                        if (indiceN != -1) Console.WriteLine($"\nEstudiante encontrado:\nNombre: {Nombres[indiceN]}\nCódigo: {Codigos[indiceN]}");
                        else Console.WriteLine("El estudiante no existe en el arreglo.");
                        break;
                    case "C":
                        do
                        {
                            Console.Write("Ingrese el código del estudiante a buscar: N00");
                            if (int.TryParse(Console.ReadLine(), out codigo) && codigo >= 100000 && codigo <= 999999) break;
                            else Console.WriteLine("Error. Ingrese un código válido.");
                        } while (true);

                        int indiceC = Array.IndexOf(Codigos, codigo);
                        if (indiceC != -1) Console.WriteLine($"\nEstudiante encontrado:\nNombre: {Nombres[indiceC]}\nCódigo: {Codigos[indiceC]}");
                        else Console.WriteLine("El estudiante no existe en el arreglo.");
                        break;
                }

                do
                {
                    Console.Write("\n¿Desea buscar otro estudiante? (SI / NO): ");
                    continuar = (Console.ReadLine() ?? "").ToUpper().Trim();
                    if (continuar != "SI" && continuar != "NO") Console.WriteLine("Error. Ingrese solo SI o NO.\n");
                } while (continuar != "SI" && continuar != "NO");
            } while (continuar == "SI");
        }
    }
}
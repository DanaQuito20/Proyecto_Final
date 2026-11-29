
using System;

namespace ProyectoFinal
{
    internal class Principal
    {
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
                Console.WriteLine("4. Modificar estudiante");
                Console.WriteLine("5. Buscar estudiante");
                Console.WriteLine("6. Salir");
                Console.WriteLine("================================");

                Console.Write("Seleccione una opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                switch (opcion)
                {
                    case 1:
                        Funciones.IngresarEstudiante();
                        break;

                    case 2:
                        Funciones.EliminarEstudiante();
                        break;

                    case 3:
                        Funciones.MostrarEstudiantes();
                        break;

                    case 4:
                        Funciones.ModificarEstudiante();
                        break;

                    case 5:
                        Funciones.BuscarEstudiante();
                        break;

                    case 6:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opcion incorrecta.");
                        break;
                }

                if (opcion != 6)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 6);
        }
    }
}

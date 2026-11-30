using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal
{
    internal class Principal
    {
        static void Main(string[] args)
        {
            int opcion; string continuar;

            do
            {
                Console.WriteLine("================================");
                Console.WriteLine("     SISTEMA DE ESTUDIANTES");
                Console.WriteLine("================================");
                Console.WriteLine("1. Ingresar estudiante");
                Console.WriteLine("2. Mostrar estudiantes");
                Console.WriteLine("3. Modificar estudiante");
                Console.WriteLine("4. Eliminar estudiante");
                Console.WriteLine("5. Buscar estudiante");
                Console.WriteLine("0. Salir");
                Console.WriteLine("================================");

                do
                {
                    Console.Write("Ingrese una opción: ");
                    if (int.TryParse(Console.ReadLine(), out opcion) && opcion >= 0 && opcion <= 5) break;
                    else Console.WriteLine("Error. Ingrese un número del 0 al 5.\n");
                } while (true);

                switch (opcion)
                {
                    case 1: Funciones.IngresarEstudiante(); break;

                    case 2: Funciones.MostrarEstudiantes(); break;

                    //case 3: Funciones.ModificarEstudiante(); break;

                    case 4:
                        string nombre; int codigo;
                        do
                        {
                            Console.Write("\nIngrese el nombre completo del estudiante: ");
                            nombre = (Console.ReadLine() ?? "").ToUpper();

                            if (nombre == "") Console.WriteLine("Error. El nombre no puede estar vacío.\n");
                        } while (nombre == "");

                        do
                        {
                            Console.Write("Ingrese el código del estudiante: N00");
                            if (int.TryParse(Console.ReadLine(), out codigo) && codigo >= 100000 && codigo <= 999999) break;
                            else Console.WriteLine("Error. Ingrese un código válido.\n");
                        } while (true);

                        Funciones.EliminarEstudiante(nombre, codigo); break;

                    case 5:
                        Funciones.BuscarEstudiante();
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                }

                do
                {
                    Console.Write("\n¿Desea regresar al menú? (SI / NO): ");
                    continuar = (Console.ReadLine() ?? "").ToUpper().Trim();

                    if (continuar != "SI" && continuar != "NO") Console.WriteLine("Error. Ingrese solo SI o NO.\n");
                } while (continuar != "SI" && continuar != "NO");
                Console.Clear();

            } while (opcion != 6);
        }
    }
}
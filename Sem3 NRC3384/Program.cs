using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem3_NRC3384
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Solicitar e imprimir el nombre, la edad
            //y la estatura de un alumno
            //ademas mostrar en que año nacio 


            //ENTRADA (Declarar variables)
            string nombre; //nombre: Juan Perez
            int edad;     //edad: 20
            float estatura;//estatura: 1.78
            int anioDEnacimiento; //año

            //PROCESO (Logica)
            Console.WriteLine(" Ingrese su nombre ");
            nombre = (Console.ReadLine());//Leer ingresando por teclado
            Console.Beep(8000,500);
            Console.WriteLine(" Ingrese su edad ");
            edad = int.Parse(Console.ReadLine());//Leer ingresando por teclado
            Console.Beep(1000, 700);
            Console.WriteLine(" Ingrese su estatura ");
            estatura = float.Parse(Console.ReadLine());//Leer ingresando por teclado
            Console.Beep(1300, 1000);

            anioDEnacimiento = 2025 - edad;

            //SALIDA  (Mostrar resultados)
            Console.WriteLine("Bienvenido!!!");
            Console.WriteLine(nombre + " tu edad es: " + edad);
            Console.WriteLine("Tu naciste el año "+anioDEnacimiento);
        }
    }
}

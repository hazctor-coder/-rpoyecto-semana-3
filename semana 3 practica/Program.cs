using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana_3_practica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Que pida e imprima el nombre, edad, estatura
            //de un alumno, y ademas que nos indique que año
            //nacio dicho alumno
            //ENTRADA
            string nombre; //Cadena de caracteres
            int edad; //21
            float estatura; //1.76

            //float decimales
            //double deciamles con mayor cantudad
            //decimal con mayor cantidad, cada uno gaurda mas bits
            //

            //PROCESO(LOGICA)
            Console.Beep(40, 1000);
            Console.WriteLine("Ingrese su nombre");
            nombre = Console.ReadLine();
            Console.Beep(900, 1000);
            Console.WriteLine("Ingrese su edad");
            edad = int.Parse(Console.ReadLine());
            Console.Beep(900, 1000);
            Console.WriteLine("Ingrese su estatura");
            estatura = float.Parse(Console.ReadLine());
            Console.Beep(900, 1000);
            int AniooNac;
            AniooNac = (2025 - edad);






            //SALIDA (mostrar resultados)
            Console.WriteLine("Bienvenido");
            Console.WriteLine(nombre + " tu edad es: " + edad);
            Console.WriteLine(" Tu estatura es: " + estatura);
            Console.WriteLine("Tu año de nacimiento es: " + AniooNac);
            Console.WriteLine("Gracias");

            


            



        }
    }
}

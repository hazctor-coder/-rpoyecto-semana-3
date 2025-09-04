using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana_3_practica_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //EntradA
            Console.Beep(900, 1000);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Ingrese las horas usadas");
            int horastl = int.Parse(Console.ReadLine());
            //OPERACION
            Console.Beep(900, 1000);
            float Costototal = horastl * 2.5f;
            //SALIDA
            Console.Beep(900, 1000);
            Console.ForegroundColor = ConsoleColor.Red; //cambiar color
            Console.WriteLine("El costo a pagar es: " + Costototal+ " Soles");
            Console.ForegroundColor = ConsoleColor.Black;

        }
    }
}

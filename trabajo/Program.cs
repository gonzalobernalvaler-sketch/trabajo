using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trabajo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Calcular el area de un triangulo en c#
            Console.Write("Ingresar la base del triangulo: ");
            int base_t = int.Parse(Console.ReadLine());
            Console.Write("Ingresar la altura del triangulo: ");
            int altura = int.Parse(Console.ReadLine());
            double area = (base_t * altura) / 2;
            Console.Write("El area del triaqngulo es: " + area + " cm^2");
            Console.ReadKey();
        }
    }
}

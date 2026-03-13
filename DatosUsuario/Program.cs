using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosUsuario
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string nombre;
            int edad;
            double estatura;
            Console.WriteLine("Ingrese su nombre y edad, la estatura tambien  :");
            nombre = Console.ReadLine();
            edad = Convert.ToInt32(Console.ReadLine());
            estatura = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Su nombre es : {0} y la edad {1} y estatura {2}", nombre,edad,estatura);
            Console.ReadKey();
        }
    }
}

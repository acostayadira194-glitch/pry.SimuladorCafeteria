using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pry.SimuladorCafeteria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nombreBebida;
            string tamano;
            double costo;

            // Bebida 1
            Console.WriteLine("Ingresa el nombre de la bebida 1");
            nombreBebida = Console.ReadLine();

            Console.WriteLine("Ingresa el tamaño de la bebida");
            tamano = Console.ReadLine();

            Console.WriteLine("Ingresa el precio");
            costo = Convert.ToDouble(Console.ReadLine());

            bebidas opcion1 = new bebidas(nombreBebida, tamano, costo);

            Console.WriteLine("\n");

            // Bebida 2
            Console.WriteLine("Ingresa el nombre de la bebida 2");
            nombreBebida = Console.ReadLine();

            Console.WriteLine("Ingresa el tamaño de la bebida");
            tamano = Console.ReadLine();

            Console.WriteLine("Ingresa el precio");
            costo = Convert.ToDouble(Console.ReadLine());

            bebidas opcion2 = new bebidas(nombreBebida, tamano, costo);

            Console.WriteLine("\n");

            // Bebida 3
            Console.WriteLine("Ingresa el nombre de la bebida 3");
            nombreBebida = Console.ReadLine();

            Console.WriteLine("Ingresa el tamaño de la bebida");
            tamano = Console.ReadLine();

            Console.WriteLine("Ingresa el precio");
            costo = Convert.ToDouble(Console.ReadLine());

            bebidas opcion3 = new bebidas(nombreBebida, tamano, costo);

            Console.WriteLine("\n");

            opcion1.descuento(10);

            opcion1.preparar();
            opcion2.preparar();
            opcion3.preparar();

            Console.WriteLine("\n RESULTADOS");

            opcion1.mostrarResultados();
            opcion2.mostrarResultados();
            opcion3.mostrarResultados();

            Console.ReadKey();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pry.SimuladorCafeteria
{
    internal class bebidas
    {
        private string nombre;
        private string tamano;
        private double precio;

        public bebidas(string nombreBebida, string medida, double costo)
        {
            nombre = nombreBebida;
            tamano = medida;
            precio = costo;
        }

        public void preparar()
        {
            Console.WriteLine("Preparando un " + nombre + " tamaño " + tamano);
        }

        public void descuento(double porcentaje)
        {
            double descuento = precio * porcentaje / 100;
            precio = precio - descuento;
        }

        public void mostrarResultados()
        {
            Console.WriteLine("Es una bebida " + nombre + " del tamaño " + tamano + " y el precio es de $" + precio);
        }
    }
}


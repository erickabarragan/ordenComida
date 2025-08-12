using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdenComida
{
    internal class Program
    {
        static void Main(string[] args)
        {
                // Constantes con los precios fijos de los productos
                const double precioHamburguesa = 5.0;
                const double precioPapas = 2.5;
                const double precioBebida = 1.5;

                // Solicitar al usuario la cantidad de hamburguesas, papas y bebidas deseadas
                Console.Write("¿Cuántas hamburguesas desea? ");
                int cantidadHamburguesas = int.Parse(Console.ReadLine());

                Console.Write("¿Cuántas papas fritas desea? ");
                int cantidadPapas = int.Parse(Console.ReadLine());

                Console.Write("¿Cuántas bebidas desea? ");
                int cantidadBebidas = int.Parse(Console.ReadLine());

                Console.Write("¿Cuántas bebidas desea? ");

                // Calcular el valor total de la orden
                double total = (cantidadHamburguesas * precioHamburguesa) + (cantidadPapas * precioPapas) + (cantidadBebidas * precioBebida);

                // Mostrar la fecha de la orden
                DateTime fechaOrden = DateTime.Now;
                Console.Write("Fecha de la orden: " + fechaOrden.ToString("yyyy-MM-dd HH:mm:ss"));

                // Mostrar el detalle de la orden y el valor total
                Console.WriteLine("\nDetalle de la orden:");
                Console.WriteLine($"{cantidadHamburguesas} hamburguesas x ${precioHamburguesa:0.00} = ${cantidadHamburguesas * precioHamburguesa:0.00}");
                Console.WriteLine($"{cantidadPapas} papas x ${precioPapas:0.00} = ${cantidadPapas * precioPapas:0.00}");
                Console.WriteLine($"{cantidadBebidas} bebidas x ${precioBebida:0.00} = ${cantidadBebidas * precioBebida:0.00}");
                Console.WriteLine("Total a pagar: $" + total.ToString("0.00"));



        }
    }
}

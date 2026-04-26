using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;


namespace Ejecucion_Pilas
{
    public class Program
    {
        static void Main(string[] args)
        {
           Pila pl = new Pila();
            pl.Apilar(3);
            pl.Apilar(7);
            pl.Apilar(42);

            int valor = pl.desapilar();
            Console.WriteLine(valor);
            Console.WriteLine(pl.desapilar());
            Console.WriteLine(pl.desapilar());
            Console.WriteLine(pl.desapilar());
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Pila
    {
        Nodo cima = null;
        public void Apilar (int d)
        {
            Nodo nuevo = new Nodo();
            nuevo.Dato = d;
            if (cima == null) 
            {
                cima = nuevo;
            }
            else
            {
                nuevo.Siguiente = cima;
                cima = nuevo;
            }
        }
        public int desapilar()
        { 
            int dato = 0;
            if (cima !=null)
            {
                dato = cima.Dato;
                cima =cima.Siguiente;
            }

            return dato;
        }
    }
}

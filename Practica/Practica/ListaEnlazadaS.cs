using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica
{
    internal class ListaEnlazadaS
    {
        private NodoS Primero {  get; set; }
        public void Agrega2daPasos(string nombre, int edad, double Compra)
        {
            NodoS nuevo = new NodoS(new Gato());
            if (Primero == null)
            {
                Primero = nuevo;
            }

            else if (Primero.Sig == null)
            {
                Primero.Sig = nuevo;
            }
            else
            {
                NodoS segundo = Primero.Sig;
                nuevo.Sig = segundo;
                Primero.Sig = nuevo;
            }
           
            
        }
    }
}

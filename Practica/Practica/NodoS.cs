using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica
{
    internal class NodoS
    { 
        public Gato nombre {  get; set; }
        public NodoS Sig {  get; set; }

        public NodoS(Gato nombre)
        {
            this.nombre = nombre;
            Sig = null;
        }
    }
}

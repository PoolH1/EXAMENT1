using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica
{
    
    internal class Gato
    {
        public string nombre {  get; set; }
        public int Edad {  get; set; }
        public double Compra { get; set; }

        public Gato(string nombre, int edad, double compra)
        {
            this.nombre = nombre;
            Edad = edad;
            Compra = compra;
        }

        public Gato()
        {

        }

        public override string? ToString()
        {
            return $"Soy {nombre}, tengo {Edad} años, cuesto S/{Compra} ";
        }
    }
}

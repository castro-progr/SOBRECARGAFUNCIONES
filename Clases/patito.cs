using SOBRECARGO_FUNCIONES.CLASES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOBRECARGO_FUNCIONES.CLASES
{
    internal class patito : Animal
    {
        private string raza;
        private string caracteristicas;

        public patito(string raza, string caracteristicas) : base(raza, "medieval")
        {
            this.raza = raza;
            this.caracteristicas = caracteristicas;
        }

        public string Raza { get => raza; }
        public string Caracteristicas { get => caracteristicas; }

        public void imprimirPatito()
        {
            base.Imprimir();
            Console.WriteLine($"Raza:  {this.raza}");
            Console.WriteLine($"Caracteristicas:  {this.caracteristicas}");
        }
    }
}

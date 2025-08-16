using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOBRECARGO_FUNCIONES.CLASES
{
    public class Perro : Animal
    {
        private string raza;
        private string color;

        public Perro(string nombre, string raza, string color) : base(nombre, "Perro")
        {
            this.raza = raza;
            this.color = color;
        }

        public string Raza { get => raza; }
        public string Color { get => color; }

        public void ImprimirPerro()
        {
            base.Imprimir();
            Console.WriteLine($"Raza: {this.raza}");
            Console.WriteLine($"Color: {this.color}");
            Console.WriteLine();
        }

        public override void caminar() // Sobrescribe el método caminar de la clase base Animal con override
        {
            Console.WriteLine($"{this.Nombre} está caminando en 4 patas.");
        }
    }
}
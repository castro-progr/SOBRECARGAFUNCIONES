using SOBRECARGO_FUNCIONES.CLASES;
using System;

Animal objAnimal1 = new Animal();

Animal objAnimal2 = new Animal("Lucas");

Animal objAnimal3 = new Animal("Leo", "Perro");


Console.WriteLine("Imprimiendo los objetos creados 1:");
objAnimal1.Imprimir();
Console.WriteLine("Imprimiendo los objetos creados 2:");
objAnimal2.Imprimir();
Console.WriteLine("Imprimiendo los objetos creados 3 :");
objAnimal3.Imprimir();

Console.WriteLine("\n\n");// Saltos de línea para mejor visualización en consola
Console.WriteLine("******");
Console.WriteLine("******");

Perro objPerro1 = new Perro("Firulais", "Pastor Alemán", "Marrón");
patito objPatito1 = new patito("Pato Real", "Amarillo con pico anaranjado");
objPerro1.ImprimirPerro();
objPatito1.imprimirPatito();
objPerro1.caminar(); // Llama al método caminar del objeto Perro
objPatito1.caminar(); // Llama al método caminar del objeto Patito

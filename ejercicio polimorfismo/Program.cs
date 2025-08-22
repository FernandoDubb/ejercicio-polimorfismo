using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Circulo c1 = new Circulo(5);       
        Rectangulo r1 = new Rectangulo(4, 6); 

        List<Forma> formas = new List<Forma>();
        formas.Add(c1);
        formas.Add(r1);

        foreach (Forma forma in formas)
        {
            Console.WriteLine($"{forma.Nombre} → Área: {forma.CalcularArea():F2}");
        }

        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }
}

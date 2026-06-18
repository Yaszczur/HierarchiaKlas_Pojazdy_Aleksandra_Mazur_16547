using System;
using System.Collections.Generic;
using HierarchiaKlasPojazdy_Aleksandra_Mazur_16547.Baza;
using HierarchiaKlasPojazdy_Aleksandra_Mazur_16547.Modele;

class Program
{
    static void Main(string[] args)
    {
        // Teraz nasza lista jest duża i różnorodna!
        List<Pojazd> pojazdy = new List<Pojazd>
        {
            new Samochod("Toyota Corolla", "Toyota", 180, 5),
            new Rower("Rower górski", "Kross", 40, 1),
            new Helikopter("Apache AH-64", "Boeing", 293, 2),
            new Amfibia("Pojazd wodno-lądowy", "AmphiCorp", 120, 4),
            new Wodnosamolot("Wodnosamolot", "Cessna", 300, 6)
        };

        Console.WriteLine("=== SYSTEM ZARZĄDZANIA POJAZDAMI ===\n");

        foreach (Pojazd pojazd in pojazdy)
        {
            Console.WriteLine(pojazd);
            Console.WriteLine(new string('=', 40));
            Console.WriteLine();
        }
    }
}
using System;
using System.Collections.Generic;

namespace CitadelDefense
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Torreta> torretas = new List<Torreta>();

            torretas.Add(new TorretaLaser("Sector Norte", 85));
            torretas.Add(new Lanzamisiles("Sector Sur", 12));

            Console.WriteLine("Sistema de Defensa CitadelDefense");
            Console.WriteLine("");

            foreach (Torreta torreta in torretas)
            {
                Console.WriteLine(torreta.Disparar());
            }

            Console.WriteLine("");
            Console.WriteLine("Fin de la simulación");

            Console.ReadKey();
        }
    }
}
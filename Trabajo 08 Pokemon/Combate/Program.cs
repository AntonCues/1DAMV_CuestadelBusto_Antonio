using System;

namespace Combate
{
    class Program
    {
        static void Main(string[] args)
        {
            Pokemon pokemon1 = new Pokemon("Charizard", 50, 12);
            Pokemon pokemon2 = new Pokemon("Mewtwo", 55, 10);

            Console.WriteLine("¡Comienza el combate entre " + pokemon1.Nombre() + " y " + pokemon2.Nombre() + "!");
            Console.WriteLine();

            int turno = 1;

            // Se repite MIENTRAS los dos estén vivos
            while (pokemon1.Estado() && pokemon2.Estado())
            {
                Console.WriteLine("--- Turno " + turno + " ---");

                pokemon1.Atacar(pokemon2);

                // Solo contraataca si sigue vivo
                if (pokemon2.Estado())
                {
                    pokemon2.Atacar(pokemon1);
                }

                Console.WriteLine();
                turno++;
            }
            // Operador ternario
            string ganador = pokemon1.Estado() ? pokemon1.Nombre() : pokemon2.Nombre();
           Console.WriteLine("El combate ha finalizado. ¡" + ganador +
              " es el vencedor!");
            //Asumo cualquier responsabilidad como ciudadadano de a pie, (cualquiera pilla un tren) si he herido la sesibilidad de alguien.

            Console.WriteLine("Pulsa una tecla para salir...");
            Console.ReadKey();
        }
    }
}
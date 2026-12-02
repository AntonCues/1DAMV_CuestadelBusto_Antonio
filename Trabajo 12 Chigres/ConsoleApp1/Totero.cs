using System;

namespace Chigres
{
    // Totero HEREDA de Paisanaje. Es el superhéroe de los chigres.
    public class Totero : Paisanaje
    {
        // ATRIBUTO PROPIO
        private int fuerzaPulso;

        // CONSTRUCTOR
        public Totero(string nombre, string apodo, int nivel, int fuerzaPulso)
            : base(nombre, apodo, nivel)
        {
            this.fuerzaPulso = fuerzaPulso;
        }

        public override void MostrarEspecialidad()
        {
            Console.WriteLine("Facción: Totero");
            Console.WriteLine("Fuerza para echar pulsos borrachos: " + fuerzaPulso);
        }

        public override int CalcularGolpe()
        {
            return fuerzaPulso * 2;
        }

        // Una faltosada al azar de las 5
        public override string SoltarFaltosada()
        {
            string[] frases =
            {
                "¡Voy a date unes hosties que la de misa te va a parecer poca!",
                "Ya tienes un ojo morau, voy a igualate l'otru.",
                "No vayas al dentista, que ya te ayudo yo. ¡Ven!",
                "No pidas turrón del duru pa Navidades, que no vas a tener con qué mascar.",
                "¡La parte contratante de la primera hostia que te voy a dar!"
            };
            return frases[azar.Next(0, frases.Length)];
        }

        // SUPERHÉROE: 1 de cada 3 veces que cae, resucita
        public override bool IntentarRevivir()
        {
            if (azar.Next(1, 4) == 1)
            {
                Escribir("¡¡POR EL PODER DE MAHOU!! ¡¡YO TENGO ESE PODER!!");
                Escribir("Se bebe un barril de cerveza y sube a 100 puntos de birra...");
                return true;
            }
            return false;
        }
    }
}
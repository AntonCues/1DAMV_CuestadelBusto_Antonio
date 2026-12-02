using System;

namespace Chigres
{
    // Macanero HEREDA de Paisanaje. El eslabón perdido.
    public class Macanero : Paisanaje
    {
        // ATRIBUTO PROPIO
        private int manaPolvos;

        // CONSTRUCTOR
        public Macanero(string nombre, string apodo, int nivel, int manaPolvos)
            : base(nombre, apodo, nivel)
        {
            this.manaPolvos = manaPolvos;
        }

        public override void MostrarEspecialidad()
        {
            Console.WriteLine("Facción: Macanero");
            Console.WriteLine("Maná de polvos mágicos: " + manaPolvos);
        }

        public override int CalcularGolpe()
        {
            return manaPolvos * 3;
        }

        // Una faltosada al azar de las 5
        public override string SoltarFaltosada()
        {
            string[] frases =
            {
                "¡Unga unga!",
                "Gorila, Maguila Gorila, ¡a la venta!",
                "¡Señor Peebles, es hora de mi postre otra vez!",
                "Debí deshacerme de Maguila ofreciéndolo como un hermoso chimpancé cuando todavía era pequeño.",
                "Como gorila, sé que soy el mejor candidato para unas elecciones... y ojalá fuera broma."
            };
            return frases[azar.Next(0, frases.Length)];
        }

        // Los Macaneros no resucitan
        public override bool IntentarRevivir()
        {
            return false;
        }
    }
}
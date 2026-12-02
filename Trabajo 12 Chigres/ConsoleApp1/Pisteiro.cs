using System;

namespace Chigres
{
    // Pisteiro HEREDA de Paisanaje. Un océano de conocimiento con un centímetro de profundidad.
    public class Pisteiro : Paisanaje
    {
        // ATRIBUTO PROPIO
        private int arrastreTute;

        // CONSTRUCTOR
        public Pisteiro(string nombre, string apodo, int nivel, int arrastreTute)
            : base(nombre, apodo, nivel)
        {
            this.arrastreTute = arrastreTute;
        }

        public override void MostrarEspecialidad()
        {
            Console.WriteLine("Facción: Pisteiro");
            Console.WriteLine("Capacidad de arrastre en el tute: " + arrastreTute);
        }

        public override int CalcularGolpe()
        {
            return arrastreTute + 8;
        }

        // Una faltosada al azar de las 5
        public override string SoltarFaltosada()
        {
            string[] frases =
            {
                "Como dijo Leticia Sabater: un cuerpo permanece en reposo o en movimiento rectilíneo uniforme salvo que una fuerza neta externa actúe sobre él.",
                "Parafraseando a Umberto Eco: Res-pecto.",
                "Todos sabemos que el manco de Newton escribió El Quijote.",
                "Aprovecho esta pelea para rendir homenaje a ese beduino tan ilustre llamado Jacques Cousteau.",
                "Robespierre fue un italiano muy amigo de Luis XVI; tuvieron alguna disputa, pero al final se arreglaron como buenos demócratas."
            };
            return frases[azar.Next(0, frases.Length)];
        }

        // Los Pisteiros no resucitan
        public override bool IntentarRevivir()
        {
            return false;
        }
    }
}
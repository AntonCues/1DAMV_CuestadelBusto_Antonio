using System;

namespace Combate
{
    public class Pokemon
    {
        private string nombre;
        private bool vivo;
        private int vida;
        private int vidaMax;
        private int poder;

        public Pokemon(string nombre, int vidaMax, int poder)
        {
            this.nombre = nombre;
            this.vidaMax = vidaMax;
            this.poder = poder;
            vida = vidaMax;      // empieza con la vida al máximo
            vivo = true;         // empieza vivo (flag levantado)
        }

        // Ataca a otro Pokémon: le hace tanto daño como su poder
        public void Atacar(Pokemon rival)
        {
            Console.WriteLine(nombre + " ataca a " + rival.Nombre() + " y le hace " + poder + " de daño.");
            rival.RecibirDanio(poder);
        }

        // Resta vida y comprueba si se ha debilitado
        public void RecibirDanio(int cantidad)
        {
            vida -= cantidad;

            if (vida <= 0)
            {
                vida = 0;
                vivo = false;    // se baja el flag
                Console.WriteLine("¡" + nombre + " ha sido quemado brutalmente!");
            }
            else
            {
                Console.WriteLine(nombre + " tiene " + vida + "/" + vidaMax + " PS.");
            }
        }

        public bool Estado()
        {
            return vivo;
        }

        public string Nombre()
        {
            return nombre;
        }
    }
}
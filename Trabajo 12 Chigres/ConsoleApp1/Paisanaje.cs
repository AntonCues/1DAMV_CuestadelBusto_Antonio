using System;
using System.Threading;

namespace Chigres
{
    // CLASE GENERAL: abstract = no se puede hacer new Paisanaje().
    // Solo se crean sus hijas: Totero, Pisteiro y Macanero.
    public abstract class Paisanaje
    {
        // ATRIBUTOS COMUNES (privados)
        private string nombre;
        private string apodo;
        private int puntosBirra;
        private int nivel;
        private bool desterrado;

        // EL AZAR: protected = lo pueden usar las hijas; static = uno solo para todos
        protected static Random azar = new Random();

        // CONSTRUCTOR
        public Paisanaje(string nombre, string apodo, int nivel)
        {
            this.nombre = nombre;
            this.apodo = apodo;
            this.nivel = nivel;
            this.puntosBirra = 100;
            this.desterrado = false;
        }

        // CONSULTAR FICHA: primero lo común y luego lo de cada facción
        public void MostrarFicha()
        {
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Apodo: " + apodo);
            Console.WriteLine("Nivel: " + nivel);
            Console.WriteLine("Puntos de birra: " + puntosBirra);
            MostrarEspecialidad();
            if (desterrado)
            {
                Console.WriteLine("Situación: DESTERRADO en el gimnasio, solo bebe kombucha");
            }
            else
            {
                Console.WriteLine("Situación: dominando los chigres");
            }
        }

        // LA PELEA: boxeo borracho contra otro paisano
        public void BoxeoBorracho(Paisanaje rival)
        {
            if (desterrado)
            {
                Escribir(nombre + " está en el gimnasio bebiendo kombucha. No puede pelear.");
            }
            else if (rival.EstaDesterrado())
            {
                Escribir("Ese paisano ya está desterrado. No se pega a uno que bebe kombucha.");
            }
            else
            {
                Escribir(nombre + " grita: " + SoltarFaltosada());

                // MULTIPLICADOR ALEATORIO: x1, x2 o x3 en cada turno
                int multiplicador = azar.Next(1, 4);
                int golpe = (CalcularGolpe() + nivel) * multiplicador;
                if (golpe < 1)
                {
                    golpe = 1;   // como mínimo 1, para que la gresca siempre acabe
                }

                if (multiplicador == 3)
                {
                    Escribir("¡¡ATAQUE ESPECIAL x3!! Ha entrado en modo Jackie Chan.");
                }
                else
                {
                    Escribir("Multiplicador de borrachera: x" + multiplicador);
                }
                Escribir(nombre + " suelta un golpe de boxeo borracho de " + golpe + " puntos.");
                rival.RecibirGolpe(golpe);
            }
        }

        // RECIBIR UN GOLPE: baja la birra
        public void RecibirGolpe(int danio)
        {
            puntosBirra -= danio;
            if (puntosBirra <= 0)
            {
                puntosBirra = 0;
                if (IntentarRevivir())
                {
                    puntosBirra = 100;
                    Escribir(nombre + " vuelve a tener 100 puntos de birra. ¡Sigue en pie!");
                }
                else
                {
                    Desterrar();
                }
            }
            else
            {
                Escribir(nombre + " se queda con " + puntosBirra + " puntos de birra.");
            }
        }

        // DESTIERRO: ha caído y suelta una frase de derrota al azar
        public void Desterrar()
        {
            desterrado = true;

            string[] frasesDerrota =
            {
                "¡A la verga, no estoy agarrando señal! ¡No estoy agarrando señal!",
                "Me he ganado un chalet con vistas a la eternidad.",
                "La fuerza no tiene precio, pero la mía está en oferta.",
                "Mi plan era perder desde el principio; todo salió a la perfección.",
                "Lo importante no es ganar, es hacer que el que ganó se sienta mal por haber tenido tanta suerte."
            };

            Escribir(nombre + " HA CAÍDO.");
            Escribir(nombre + " comenta: " + frasesDerrota[azar.Next(0, frasesDerrota.Length)]);
            Escribir("Queda DESTERRADO al gimnasio. A partir de ahora, solo kombucha.");
        }

        // CONSULTAR SI ESTÁ DESTERRADO (como el Estado() del Pokémon)
        public bool EstaDesterrado()
        {
            return desterrado;
        }

        // RESUMEN EN UNA LÍNEA (para la lista de alistados)
        public string Resumen()
        {
            string estado = desterrado ? "En el gimnasio" : "En pie";
            return nombre + " (" + apodo + ") · Birra: " + puntosBirra + " · " + estado;
        }

        // MÉTODOS ABSTRACTOS: sin cuerpo, cada facción pone el suyo
        public abstract void MostrarEspecialidad();
        public abstract int CalcularGolpe();
        public abstract string SoltarFaltosada();
        public abstract bool IntentarRevivir();

        // ESCRIBIR LETRA A LETRA (protected: también lo usan las hijas)
        protected void Escribir(string texto)
        {
            for (int i = 0; i < texto.Length; i++)
            {
                Console.Write(texto[i]);
                Thread.Sleep(30);    // 30 milisegundos entre letra y letra
            }
            Console.WriteLine();
            Thread.Sleep(400);       // pausa al acabar la frase
        }
    }
}
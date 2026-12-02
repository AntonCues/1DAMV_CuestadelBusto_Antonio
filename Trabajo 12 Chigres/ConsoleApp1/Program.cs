using System;
using System.Threading;

namespace Chigres
{
    class Program
    {
        static void Main(string[] args)
        {
            // Hasta 3 paisanos en variables. null = hueco vacío
            Paisanaje paisano1 = null;
            Paisanaje paisano2 = null;
            Paisanaje paisano3 = null;

            int opcion = 0;

            Console.WriteLine("=== LA GUERRA DE LOS CHIGRES DE RIBADESELLA ===");

            while (opcion != 4)
            {
                Console.WriteLine();
                MostrarAlistados(paisano1, paisano2, paisano3);
                Console.WriteLine();
                Console.WriteLine("1. Alistar miembro");
                Console.WriteLine("2. Consultar ficha");
                Console.WriteLine("3. Gresca total");
                Console.WriteLine("4. Salir");
                Console.Write("Elige una opción: ");
                opcion = LeerNumero(1, 4);
                Console.WriteLine();

                if (opcion == 1)
                {
                    // ALISTAR
                    if (paisano1 != null && paisano2 != null && paisano3 != null)
                    {
                        Console.WriteLine("El chigre está lleno: ya hay 3 paisanos.");
                    }
                    else
                    {
                        Paisanaje nuevo = CrearPaisano();
                        if (paisano1 == null)
                        {
                            paisano1 = nuevo;
                            Console.WriteLine("Alistado como paisano 1.");
                        }
                        else if (paisano2 == null)
                        {
                            paisano2 = nuevo;
                            Console.WriteLine("Alistado como paisano 2.");
                        }
                        else
                        {
                            paisano3 = nuevo;
                            Console.WriteLine("Alistado como paisano 3.");
                        }
                    }
                }
                else if (opcion == 2)
                {
                    // CONSULTAR FICHA
                    Console.Write("¿Qué paisano quieres ver? (1, 2 o 3): ");
                    Paisanaje elegido = Elegir(LeerNumero(1, 3), paisano1, paisano2, paisano3);
                    Console.WriteLine();

                    if (elegido == null)
                    {
                        Console.WriteLine("Ahí no hay nadie alistado.");
                    }
                    else
                    {
                        Console.WriteLine("========== FICHA DEL PAISANO ==========");
                        elegido.MostrarFicha();
                        Console.WriteLine("=======================================");
                    }
                    Pausa();
                }
                else if (opcion == 3)
                {
                    // GRESCA TOTAL: se pegan solos por turnos hasta que queda uno
                    if (ContarActivos(paisano1, paisano2, paisano3) < 2)
                    {
                        Console.WriteLine("Para una gresca hacen falta al menos dos paisanos en pie.");
                    }
                    else
                    {
                        Console.WriteLine("¡¡GRESCA TOTAL EN EL CHIGRE!!");
                        int ronda = 1;

                        while (ContarActivos(paisano1, paisano2, paisano3) > 1)
                        {
                            Console.WriteLine();
                            Console.WriteLine("----- RONDA " + ronda + " -----");
                            Turno(1, paisano1, paisano2, paisano3);
                            Turno(2, paisano1, paisano2, paisano3);
                            Turno(3, paisano1, paisano2, paisano3);
                            ronda++;

                            if (ContarActivos(paisano1, paisano2, paisano3) > 1)
                            {
                                Console.WriteLine();
                                MostrarAlistados(paisano1, paisano2, paisano3);
                                Console.WriteLine();
                                Console.WriteLine("(Pulsa una tecla para la siguiente ronda)");
                                Console.ReadKey(true);   // espera a que el usuario pulse una tecla
                            }
                        }

                        Console.WriteLine();
                        Console.WriteLine("========== SE ACABÓ LA GRESCA ==========");
                        Console.WriteLine("Quien domina los chigres es:");
                        Paisanaje ganador = Ganador(paisano1, paisano2, paisano3);
                        ganador.MostrarFicha();
                        Console.WriteLine("========================================");
                    }
                    Pausa();
                }
                else
                {
                    Console.WriteLine("Se cierra el chigre. ¡Hasta la próxima ronda!");
                }
            }

            Console.WriteLine("Pulsa una tecla para salir...");
            Console.ReadKey();
        }

        // Se para hasta que pulses una tecla, para que dé tiempo a leer
        static void Pausa()
        {
            Console.WriteLine();
            Console.WriteLine("(Pulsa una tecla para volver al menú)");
            Console.ReadKey(true);
        }

        // Pide los datos y crea un paisano de la facción elegida
        static Paisanaje CrearPaisano()
        {
            Console.WriteLine("¿De qué facción es?");
            Console.WriteLine("1. Totero   2. Pisteiro   3. Macanero");
            Console.Write("Facción: ");
            int faccion = LeerNumero(1, 3);

            Console.Write("Nombre: ");
            string nombre = LeerTexto();
            Console.Write("Apodo: ");
            string apodo = LeerTexto();
            Console.Write("Nivel (1 a 10): ");
            int nivel = LeerNumero(1, 10);

            if (faccion == 1)
            {
                Console.Write("Fuerza para echar pulsos borrachos (1 a 10): ");
                int fuerza = LeerNumero(1, 10);
                return new Totero(nombre, apodo, nivel, fuerza);
            }
            else if (faccion == 2)
            {
                Console.Write("Capacidad de arrastre en el tute (1 a 10): ");
                int arrastre = LeerNumero(1, 10);
                return new Pisteiro(nombre, apodo, nivel, arrastre);
            }
            else
            {
                Console.Write("Maná de polvos mágicos (1 a 10): ");
                int mana = LeerNumero(1, 10);
                return new Macanero(nombre, apodo, nivel, mana);
            }
        }

        // Devuelve el paisano según el número (1, 2 o 3)
        static Paisanaje Elegir(int numero, Paisanaje p1, Paisanaje p2, Paisanaje p3)
        {
            if (numero == 1)
            {
                return p1;
            }
            else if (numero == 2)
            {
                return p2;
            }
            else
            {
                return p3;
            }
        }

        // ¿Está en pie? (existe y no está desterrado)
        static bool Activo(Paisanaje p)
        {
            return p != null && !p.EstaDesterrado();
        }

        // Cuántos paisanos siguen en pie
        static int ContarActivos(Paisanaje p1, Paisanaje p2, Paisanaje p3)
        {
            int total = 0;
            if (Activo(p1)) { total++; }
            if (Activo(p2)) { total++; }
            if (Activo(p3)) { total++; }
            return total;
        }

        // Un turno: el paisano de esa posición ataca al siguiente que siga en pie
        static void Turno(int posicion, Paisanaje p1, Paisanaje p2, Paisanaje p3)
        {
            Paisanaje atacante = Elegir(posicion, p1, p2, p3);

            if (Activo(atacante) && ContarActivos(p1, p2, p3) > 1)
            {
                Paisanaje rival = null;
                if (posicion == 1)
                {
                    if (Activo(p2)) { rival = p2; } else { rival = p3; }
                }
                else if (posicion == 2)
                {
                    if (Activo(p3)) { rival = p3; } else { rival = p1; }
                }
                else
                {
                    if (Activo(p1)) { rival = p1; } else { rival = p2; }
                }

                Console.WriteLine();
                atacante.BoxeoBorracho(rival);
            }
        }

        // El único que queda en pie
        static Paisanaje Ganador(Paisanaje p1, Paisanaje p2, Paisanaje p3)
        {
            if (Activo(p1)) { return p1; }
            else if (Activo(p2)) { return p2; }
            else { return p3; }
        }

        // Muestra quién está alistado en cada hueco
        static void MostrarAlistados(Paisanaje p1, Paisanaje p2, Paisanaje p3)
        {
            Console.WriteLine("--- PAISANOS ALISTADOS ---");
            Console.WriteLine("Paisano 1: " + (p1 == null ? "(hueco libre)" : p1.Resumen()));
            Console.WriteLine("Paisano 2: " + (p2 == null ? "(hueco libre)" : p2.Resumen()));
            Console.WriteLine("Paisano 3: " + (p3 == null ? "(hueco libre)" : p3.Resumen()));
        }

        // El mensaje del portero del chigre cuando escribes algo mal
        static void Bronca()
        {
            Console.WriteLine("¿A qué andes, oh? ¿A ti pídente el DNI pa entrar al chigre o qué?");
        }

        // Lee un número entre minimo y maximo. Si no cumple, bronca y lo vuelve a pedir
        static int LeerNumero(int minimo, int maximo)
        {
            int numero;
            bool valido = int.TryParse(Console.ReadLine(), out numero) && numero >= minimo && numero <= maximo;

            while (!valido)
            {
                Bronca();
                Console.Write("Tienes que escribir un número del " + minimo + " al " + maximo + ": ");
                valido = int.TryParse(Console.ReadLine(), out numero) && numero >= minimo && numero <= maximo;
            }
            return numero;
        }

        // Lee un texto que no puede estar vacío. Si lo está, bronca y lo vuelve a pedir
        static string LeerTexto()
        {
            string texto = Console.ReadLine();

            while (texto == null || texto.Trim() == "")
            {
                Bronca();
                Console.Write("Escribe algo, que esto no puede quedar en blanco: ");
                texto = Console.ReadLine();
            }
            return texto;
        }
    }
}
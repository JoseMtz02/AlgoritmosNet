using AlgoritmosEvaluacion.Helpers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AlgoritmosEvaluacion.Algoritmos
{
    public class Ahorcado
    {
        private static readonly MenuHelper _helper = new();
        private static readonly string[] Palabras =
        {
            "programacion", "computadora", "tecnologia",
            "codigo", "celular", "juegos", "backend"
        };

        public static async Task Ejecutar()
        {
            _helper.MostrarTitulo("Juego del Ahorcado");
            await Iniciar();
        }

        private static async Task Iniciar()
        {
            Random random = new();
            string palabra = Palabras[random.Next(Palabras.Length)].ToUpper();

            HashSet<char> letrasAdivinadas = new();
            int errores = 0;
            int maxErrores = 5;

            while (errores < maxErrores)
            {
                MostrarEstado(palabra, letrasAdivinadas, errores, maxErrores);
                bool completa = true;
                foreach (char c in palabra)
                {
                    if (!letrasAdivinadas.Contains(c))
                    {
                        completa = false;
                        break;
                    }
                }

                if (completa)
                {
                    Console.WriteLine($"\n¡Felicidades! Adivinaste la palabra: {palabra}");
                    break;
                }

                Console.Write("Ingresa una letra: ");
                string? texto = Console.ReadLine()?.ToUpper();

                if (string.IsNullOrWhiteSpace(texto) || texto.Length != 1 || !char.IsLetter(texto[0]))
                {
                    Console.WriteLine("Ingresa una letra válida.");
                    continue;
                }

                char letra = texto[0];

                if (letrasAdivinadas.Contains(letra))
                {
                    Console.WriteLine("Esa letra ya fue intentada.");
                    continue;
                }

                bool coincide = false;
                foreach (char c in palabra)
                {
                    if (c == letra)
                    {
                        coincide = true;
                        letrasAdivinadas.Add(letra);
                        break;
                    }
                }

                if (!coincide)
                {
                    errores++;
                    Console.WriteLine($"Letra incorrecta. Intentos restantes: {maxErrores - errores}");
                }
            }

            if (errores >= maxErrores)
                Console.WriteLine($"\nPerdiste. La palabra era: {palabra}");

            if (JugarDeNuevo())
                await Iniciar();
        }

        private static void MostrarEstado(string palabra, HashSet<char> letras, int errores, int maxErrores)
        {
            Console.Clear();
            _helper.MostrarTitulo("AHORCADO");

            foreach (char c in palabra)
            {
                if (letras.Contains(c))
                    Console.Write(c + " ");
                else
                    Console.Write("_ ");
            }

            Console.WriteLine($"\nErrores: {errores}/{maxErrores}");
        }

        private static bool JugarDeNuevo()
        {
            Console.Write("\n¿Jugar otra vez? (s/n): ");
            string? r = Console.ReadLine()?.ToLower();
            return r == "s" || r == "si";
        }
    }
}

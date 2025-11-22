using AlgoritmosEvaluacion.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AlgoritmosEvaluacion.Algoritmos
{
    public class Palindromo
    {
        private static readonly MenuHelper _helper = new();
        public static async Task Ejecutar()
        {
            _helper.MostrarTitulo("Validador de Palindromos");
            System.Console.WriteLine("Ingresa una palabra o texto");
            var texto = System.Console.ReadLine();

            if (string.IsNullOrWhiteSpace(texto))
            {
                _helper.MostrarError("Ingresa un texto valido.");
                return;
            }

            try
            {
                var TextClean =  LimpiarTexto(texto);
                var isPalindromo = ValidarPalindromo(TextClean, 0, TextClean.Length - 1);

                System.Console.WriteLine("\nRESULTADO:");
                System.Console.WriteLine($"Texto original: '{texto}'");
                System.Console.WriteLine($"Texto limpio: '{TextClean}'");
                System.Console.WriteLine($"Longitud: {TextClean.Length} caracteres");

                if (isPalindromo)
                {
                    _helper.MostrarExito($"¡'{texto}' ES UN PALÍNDROMO!");
                    MostrarEjemplos();
                }
                else
                {
                    System.Console.WriteLine($"'{texto}' NO es un palíndromo");
                }
            }
            catch (Exception ex)
            {
                _helper.MostrarError(ex.Message);
            }
            await Task.CompletedTask;
        }

        private static string LimpiarTexto(string texto)
        {
            var textoSinEspeciales = Regex.Replace(texto, @"[^a-zA-Z0-9]", "");
            return textoSinEspeciales.ToLowerInvariant();
        }

        private static bool ValidarPalindromo(string texto, int inicio, int fin)
        {
            if (inicio >= fin)
                return true;

            if (texto[inicio] != texto[fin])
                return false;

            return ValidarPalindromo(texto, inicio + 1, fin - 1);
        }

        private static void MostrarEjemplos()
        {
            System.Console.WriteLine("\nOtros ejemplos de palindromos:");
            System.Console.WriteLine("Somos o no somos");
            System.Console.WriteLine("12321");
        }


    }
}

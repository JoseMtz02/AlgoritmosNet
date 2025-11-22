using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgoritmosEvaluacion.Helpers
{
    public class MenuHelper
    {
        public void MostrarMenu()
        {

            System.Console.WriteLine("           MENÚ DE ALGORITMOS");
            System.Console.WriteLine("|-------------------------------------|");
            System.Console.WriteLine("|  1. Validador de Palíndromos        |");
            System.Console.WriteLine("|  2. Calculadora de Edad Exacta      |");
            System.Console.WriteLine("|  3. Generador de Contraseñas        |");
            System.Console.WriteLine("|  4. Sucesión de Fibonacci           |");
            System.Console.WriteLine("|  5. Juego del Ahorcado              |");
            System.Console.WriteLine("|  0. Salir                           |");
            System.Console.WriteLine("|-------------------------------------|");
            System.Console.Write("Selecciona una opción: ");
        }

        public void MostrarSeparador()
        {
            System.Console.WriteLine(new String('=', 50));
        }

        public void MostrarTitulo(string titulo)
        {
            System.Console.WriteLine($"\n{titulo}");
            MostrarSeparador();
        }

        public void MostrarError(string mensaje)
        {
            System.Console.WriteLine($"Error:{mensaje}");
        }

        public void MostrarExito(string mensaje)
        {
            System.Console.WriteLine($"Exito: {mensaje}");
        }
        public void MostrarInfo(string mensaje)
        {
            System.Console.WriteLine($"Informacion: {mensaje}");
        }
    }
}

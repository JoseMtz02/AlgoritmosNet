using AlgoritmosEvaluacion.Helpers;
using System;
using System.Text;
using System.Threading.Tasks;

namespace AlgoritmosEvaluacion.Algoritmos
{
    public class Fibonacci
    {
        private static readonly MenuHelper _helper = new();

        public static async Task Ejecutar()
        {
            _helper.MostrarTitulo("Generador de Sucesión Fibonacci (Recursivo)");

            Console.Write("Ingresa la cantidad de números a generar: ");
            var entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out int cantidad) || cantidad < 1)
            {
                _helper.MostrarError("Ingresa un número válido mayor a 0.");
                return;
            }

            try
            {
                var resultado = GenerarSecuencia(cantidad);

                Console.WriteLine("\nRESULTADO:");
                Console.WriteLine($"Cantidad solicitada: {cantidad}");
                Console.WriteLine("Secuencia Fibonacci:");
                Console.WriteLine(resultado);
            }
            catch (Exception ex)
            {
                _helper.MostrarError(ex.Message);
            }

            await Task.CompletedTask;
        }

        public static string GenerarSecuencia(int cantidad)
        {
            if (cantidad < 1 || cantidad > 1000)
                return "N/A";

            if (cantidad == 1)
                return "0";

            var resultado = new StringBuilder("0 1");
            GenerarRecursivo(resultado, 0, 1, cantidad - 2);

            return resultado.ToString();
        }

        private static void GenerarRecursivo(StringBuilder resultado, int anterior, int actual, int restantes)
        {
            if (restantes == 0)
                return;

            int siguiente = anterior + actual;
            resultado.Append($" {siguiente}");

            GenerarRecursivo(resultado, actual, siguiente, restantes - 1);
        }
    }
}

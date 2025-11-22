using AlgoritmosEvaluacion.Algoritmos;
using AlgoritmosEvaluacion.Helpers;

namespace AlgoritmosEvaluacion;

class Program
{
    static async Task Main(string[] args)
    {
        var menuHelper = new MenuHelper();

        System.Console.Clear();
        System.Console.WriteLine(" ALGORITMOS EVALUACION ");
        System.Console.WriteLine();

        while (true)
        {
            menuHelper.MostrarMenu();
            var opcion = System.Console.ReadLine();

            var continuar = await ProcesarOpcion(opcion);
            if (!continuar) break;

            System.Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            System.Console.ReadKey();
            System.Console.Clear();
        }
    }

    static async Task<bool> ProcesarOpcion(string? opcion)
    {
        try
        {
            switch (opcion)
            {
                case "1":
                    await Palindromo.Ejecutar();
                    break;
                case "2":
                    await CalculadoraEdad.Ejecutar();
                    break;
                case "3":
                    await GeneradorContrasena.Ejecutar();
                    break;
                case "4":
                    await Fibonacci.Ejecutar();
                    break;
                case "5":
                    await Ahorcado.Ejecutar();
                    break;
                case "0":
                    System.Console.WriteLine("¡Hasta luego!");
                    return false;
                default:
                    System.Console.WriteLine("Opción no válida. Intenta de nuevo.");
                    break;
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }

        return true;
    }
}
using AlgoritmosEvaluacion.Helpers;
using System;
using System.Text;

namespace AlgoritmosEvaluacion.Algoritmos
{
    public static class GeneradorContrasena
    {
        private static readonly MenuHelper _helper = new();
        private static readonly string Mayusculas = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private static readonly string Minusculas = "abcdefghijklmnopqrstuvwxyz";
        private static readonly string Numeros = "0123456789";
        private static readonly string Especiales = "!@#$%^&*()_+-=[]{}|;:,.<>?";

        public static async Task Ejecutar()
        {
            _helper.MostrarTitulo("GENERADOR DE CONTRASEÑAS");

            try
            {
                int longitud = SolicitarLongitud();
                bool incluirEspeciales = SolicitarCaracteresEspeciales();

                string contrasena = GenerarContrasena(longitud, incluirEspeciales);

                _helper.MostrarSeparador();
                Console.WriteLine("Contraseña generada:");
                Console.WriteLine(contrasena);
                _helper.MostrarSeparador();

                if (PreguntarGenerarOtra())
                {
                    await Ejecutar();
                }
            }
            catch (Exception ex)
            {
                _helper.MostrarError(ex.Message);
            }

            await Task.CompletedTask;
        }

        private static int SolicitarLongitud()
        {
            Console.Write("Longitud (mínimo 8): ");
            string? input = Console.ReadLine();

            if (string.IsNullOrEmpty(input) || !int.TryParse(input, out int longitud) || longitud < 8)
                throw new ArgumentException("La longitud debe ser un número mayor o igual a 8");

            return longitud;
        }

        private static bool SolicitarCaracteresEspeciales()
        {
            Console.Write("¿Incluir caracteres especiales? (s/n) [s]: ");
            string? respuesta = Console.ReadLine();
            respuesta = respuesta?.ToLower() ?? string.Empty;
            return string.IsNullOrEmpty(respuesta) || respuesta == "s" || respuesta == "si";
        }

        private static string GenerarContrasena(int longitud, bool incluirEspeciales)
        {
            Random random = new Random();
            StringBuilder contrasena = new StringBuilder();

            string caracteres = Mayusculas + Minusculas + Numeros;
            if (incluirEspeciales)
                caracteres += Especiales;

            contrasena.Append(Mayusculas[random.Next(Mayusculas.Length)]);
            contrasena.Append(Numeros[random.Next(Numeros.Length)]);
            if (incluirEspeciales)
                contrasena.Append(Especiales[random.Next(Especiales.Length)]);

            while (contrasena.Length < longitud)
            {
                contrasena.Append(caracteres[random.Next(caracteres.Length)]);
            }

            return Mezclar(contrasena.ToString(), random);
        }

        private static string Mezclar(string contrasena, Random random)
        {
            char[] array = contrasena.ToCharArray();
            for (int i = array.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                char temp = array[i];
                array[i] = array[j];
                array[j] = temp;
            }
            return new string(array);
        }

        private static bool PreguntarGenerarOtra()
        {
            Console.Write("¿Generar otra contraseña? (s/n): ");
            string? respuesta = Console.ReadLine();
            respuesta = respuesta?.ToLower() ?? string.Empty;
            return respuesta == "s" || respuesta == "si";
        }
    }
}

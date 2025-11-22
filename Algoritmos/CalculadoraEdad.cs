using AlgoritmosEvaluacion.Helpers;

namespace AlgoritmosEvaluacion.Algoritmos
{
    public static class CalculadoraEdad
    {
        private static readonly MenuHelper _helper = new();

        private static readonly (string mensaje, string campo)[] CamposFecha =
        {
            ("Año de nacimiento (YYYY): ", "año"),
            ("Mes de nacimiento (1-12): ", "mes"),
            ("Día de nacimiento (1-31): ", "día"),
            ("Hora de nacimiento (0-23): ", "hora") 
        };

        public static async Task Ejecutar()
        {
            _helper.MostrarTitulo("CALCULADORA DE EDAD EXACTA");

            try
            {
                var fechaNacimiento = PedirFecha();
                var resultado = CalcularEdad(fechaNacimiento);
                MostrarResultados(resultado, fechaNacimiento);
            }
            catch (Exception ex)
            {
                _helper.MostrarError(ex.Message);
            }

            await Task.CompletedTask;
        }

        private static DateTime PedirFecha()
        {
            var valores = new int[4]; 

            for (int i = 0; i < CamposFecha.Length; i++)
            {
                System.Console.Write(CamposFecha[i].mensaje);
                var input = System.Console.ReadLine();

                if (!int.TryParse(input, out valores[i]))
                    throw new ArgumentException($"El campo {CamposFecha[i].campo} debe ser un número válido.");
            }

            var fecha = new DateTime(valores[0], valores[1], valores[2], valores[3], 0, 0);
            ValidarFecha(fecha);
            return fecha;
        }

        private static void ValidarFecha(DateTime fecha)
        {
            if (fecha > DateTime.Now)
                throw new ArgumentException("La fecha de nacimiento no puede ser futura");

            if (fecha < DateTime.Now.AddYears(-120))
                throw new ArgumentException("La fecha de nacimiento no es realista");
        }

        private static (int años, int meses, int semanas, int dias, int horas) CalcularEdad(DateTime fechaNacimiento)
        {
            var fechaActual = DateTime.Now;
            var diferencia = fechaActual - fechaNacimiento;

            var años = fechaActual.Year - fechaNacimiento.Year;
            var meses = fechaActual.Month - fechaNacimiento.Month;
            var dias = fechaActual.Day - fechaNacimiento.Day;

            if (meses < 0 || (meses == 0 && dias < 0))
            {
                años--;
                meses += 12;
            }

            if (dias < 0)
            {
                meses--;
                var diasEnMesAnterior = DateTime.DaysInMonth(fechaActual.AddMonths(-1).Year, fechaActual.AddMonths(-1).Month);
                dias += diasEnMesAnterior;
            }

            var semanasTotal = (int)(diferencia.TotalDays / 7);
            var horasTotal = (int)diferencia.TotalHours;

            return (años, meses, semanasTotal, dias, horasTotal);
        }

        private static void MostrarResultados((int años, int meses, int semanas, int dias, int horas) resultado, DateTime fechaNacimiento)
        {
            _helper.MostrarSeparador();
            System.Console.WriteLine("RESUMEN DE TU EDAD:");
            _helper.MostrarSeparador();

            System.Console.WriteLine($"Fecha de nacimiento: {fechaNacimiento:dd/MM/yyyy HH:mm}");
            System.Console.WriteLine("\nEDAD EXACTA:");
            System.Console.WriteLine($"Años: {resultado.años}");
            System.Console.WriteLine($"Meses: {resultado.meses}");
            System.Console.WriteLine($"Semanas: {resultado.semanas}");
            System.Console.WriteLine($"Días: {resultado.dias}");
            System.Console.WriteLine($"Horas totales: {resultado.horas:N0}");
        }
    }
}
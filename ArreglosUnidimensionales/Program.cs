using ArreglosUnidimensionales.Services.Problema_1;
using ArreglosUnidimensionales.Services.Problema_2;
using ArreglosUnidimensionales.Services.Problema_3;

namespace ArreglosUnidimensionales;
class Program
{
    static void Main(string[] args)
    {
        RunProblem1(new SalesAnalyzer());
        Console.WriteLine("\n-----------------------------------\n");
            
        RunProblem2(new TemperatureAnalyzer());
        Console.WriteLine("\n-----------------------------------\n");
            
        RunProblem3(new ArrayProcessor());
            
        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
        
        static void RunProblem1(ISalesAnalyzer analyzer)
        {
            Console.WriteLine("=== Problema 1: Ventas Diarias ===");
            decimal[] sales = new decimal[7];
            
            for (int i = 0; i < 7; i++)
            {
                Console.Write($"Ingrese la venta del día {i + 1}: ");
                sales[i] = decimal.Parse(Console.ReadLine() ?? "0");
            }

            var result = analyzer.AnalyzeWeeklySales(sales);
            
            Console.WriteLine($"\nTotal vendido en la semana: {result.Total:C2}");
            Console.WriteLine($"Promedio diario: {result.Average:C2}");
            Console.WriteLine($"El día con la venta máxima fue el día {result.MaxDay} con {result.MaxSale:C2}");
        }

        static void RunProblem2(ITemperatureAnalyzer analyzer)
        {
            Console.WriteLine("=== Problema 2: Temperaturas ===");
            decimal[] temps = new decimal[10];
            
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Ingrese la temperatura del día {i + 1} (°C): ");
                temps[i] = decimal.Parse(Console.ReadLine() ?? "0");
            }

            var result = analyzer.Analyze(temps, 30m);
            
            Console.WriteLine($"\nTemperatura más alta: {result.Max}°C");
            Console.WriteLine($"Temperatura más baja: {result.Min}°C");
            Console.WriteLine($"Promedio de temperaturas: {result.Average:F2}°C");
            Console.WriteLine($"Días por encima de 30°C: {result.DaysAboveThreshold}");
        }

        static void RunProblem3(IArrayProcessor processor)
        {
            Console.WriteLine("=== Problema 3: Inversión de Arreglo ===");
            decimal[] numbers = new decimal[6];
            
            for (int i = 0; i < 6; i++)
            {
                Console.Write($"Ingrese el número {i + 1}: ");
                numbers[i] = decimal.Parse(Console.ReadLine() ?? "0");
            }

            decimal[] reversedNumbers = processor.ReverseArray(numbers);
            
            Console.WriteLine("\nArreglo original: " + string.Join(", ", numbers));
            Console.WriteLine("Arreglo invertido: " + string.Join(", ", reversedNumbers));
        }
    }
}
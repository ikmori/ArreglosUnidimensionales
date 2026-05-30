namespace ArreglosUnidimensionales.Services.Problema_2;

public class TemperatureAnalyzer: ITemperatureAnalyzer
{
    public (decimal Max, decimal Min, decimal Average, int DaysAboveThreshold) Analyze(decimal[] temperatures, decimal threshold)
    {
        if (temperatures.Length != 10)
            throw new ArgumentException("El arreglo debe contener exactamente 10 temperaturas.");

        decimal max = temperatures.Max();
        decimal min = temperatures.Min();
        decimal average = temperatures.Average();
        int daysAbove = temperatures.Count(t => t > threshold);

        return (max, min, average, daysAbove);
    }
}
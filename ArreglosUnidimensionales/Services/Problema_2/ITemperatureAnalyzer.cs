namespace ArreglosUnidimensionales.Services.Problema_2;

public interface ITemperatureAnalyzer
{
    (decimal Max, decimal Min, decimal Average, int DaysAboveThreshold) Analyze(decimal[] temperatures, decimal threshold);
}
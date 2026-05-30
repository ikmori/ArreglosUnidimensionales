namespace ArreglosUnidimensionales.Services.Problema_1;

public class SalesAnalyzer: ISalesAnalyzer
{
    public (decimal Total, decimal Average, int MaxDay, decimal MaxSale) AnalyzeWeeklySales(decimal[] dailySales)
    {
        if (dailySales.Length != 7)
            throw new ArgumentException("El arreglo debe contener exactamente 7 días de ventas.");

        decimal total = dailySales.Sum();
        decimal average = total / 7;
            
        decimal maxSale = dailySales.Max();
        int maxDay = Array.IndexOf(dailySales, maxSale) + 1;

        return (total, average, maxDay, maxSale);
    }
}
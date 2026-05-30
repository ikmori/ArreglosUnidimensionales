namespace ArreglosUnidimensionales.Services.Problema_1;

public interface ISalesAnalyzer
{
    (decimal Total, decimal Average, int MaxDay, decimal MaxSale) AnalyzeWeeklySales(decimal[] dailySales);
}
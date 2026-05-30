namespace ArreglosUnidimensionales.Services.Problema_3;

public class ArrayProcessor: IArrayProcessor
{
    public decimal[] ReverseArray(decimal[] numbers)
    {
        if (numbers.Length != 6)
            throw new ArgumentException("El arreglo debe contener exactamente 6 números.");
        
        decimal[] reversed = new decimal[numbers.Length];
        Array.Copy(numbers, reversed, numbers.Length);
        Array.Reverse(reversed);
            
        return reversed;
    }
}
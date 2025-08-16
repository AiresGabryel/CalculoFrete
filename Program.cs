using System;

class CalculoFreteRapido
{
    static void Main()
    {
        // Lê o peso em quilos
        Console.WriteLine("Entre com o peso em kg: ");
        double peso = Convert.ToDouble(Console.ReadLine());

        // TODO: Leia o valor do frete por quilo
        Console.WriteLine("Entre com o valor do frete por Kg: ");
        double valorFreteKg = Convert.ToDouble(Console.ReadLine());
        // TODO: Calcule o valor total do frete
        var totalFrete = peso * valorFreteKg;
        
        // TODO: Exiba o valor formatado com duas casas decimais
        
        Console.WriteLine($"Peso: {peso} \nValor do frete: {valorFreteKg} \nTotal: {totalFrete:F2}");
        
    }
}
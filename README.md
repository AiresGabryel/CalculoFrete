# Desafio de Código: Cálculo de Frete

---

## 📝 Descrição

Este programa em C# foi desenvolvido para calcular o valor total de um frete. O cálculo é feito com base no peso da carga em quilos e no valor do frete por quilo.

A solução lê o peso e o valor do frete como entrada do usuário, realiza o cálculo e, em seguida, exibe o valor total do frete formatado com exatamente duas casas decimais.

## 🚀 Como Executar

1.  Certifique-se de ter o .NET SDK instalado em sua máquina.
2.  Salve o código-fonte em um arquivo chamado `Program.cs`.
3.  Abra o terminal na pasta onde o arquivo foi salvo.
4.  Execute o seguinte comando para compilar e rodar a aplicação:
    
    ```bash
    dotnet run
    ```
5.  O programa solicitará as duas entradas necessárias (peso e valor do frete por quilo). Digite os valores e pressione `Enter` após cada um.

## ⚙️ Entradas e Saídas

O programa espera duas entradas do tipo `double`:

1.  **Peso da carga (em quilos)**
2.  **Valor do frete por quilo**

O programa retorna o **valor total do frete**, formatado com duas casas decimais.

### Exemplos

A seguir, a tabela de exemplos para validação dos resultados:

| Entrada (Peso / Valor por Kg) | Saída Esperada |
| :---------------------------- | :------------- |
| 10.0 / 5.0                    | 50.00          |
| 3.5 / 12.0                    | 42.00          |
| 7.5 / 5.0                     | 37.50          |

*Note que a saída deve ser formatada com duas casas decimais, mesmo que o resultado seja um número inteiro.*

## 💡 Solução do Código

```csharp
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
using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("Informe o valor: ");
            double valor = double.Parse(Console.ReadLine());

            Console.Write("Informe a data de vencimento (dd/MM/yyyy): ");
            string dataStr = Console.ReadLine();

            DateTime vencimento;

            if (!DateTime.TryParse(dataStr, out vencimento) || valor < 0)
            {
                Console.WriteLine("Data ou Valor inválido! Tente novamente.\n");
                continue; 
            }

            DateTime hoje = DateTime.Today;

            int diasAtraso = (hoje - vencimento).Days;

            if (diasAtraso < 0)
            {
                Console.WriteLine("Ainda não venceu. Sem juros.");
                Console.WriteLine();
                continue; 
            }

            double juros = valor * 0.025 * diasAtraso;
            double total = valor + juros;

            Console.WriteLine($"Dias de atraso: {diasAtraso}");
            Console.WriteLine($"Juros: R${juros:F2}");
            Console.WriteLine($"Valor total: R${total:F2}");
            Console.WriteLine();
        }
    }
}

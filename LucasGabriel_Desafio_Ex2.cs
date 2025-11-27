using System;
using System.Text.Json;

class Program
{
    static void Main()
    {
        string json = @"
        {
	        ""estoque"":
	        [
	          { ""codigoProduto"": 101, ""descricaoProduto"": ""Caneta Azul"", ""estoque"": 150 },
	          { ""codigoProduto"": 102, ""descricaoProduto"": ""Caderno Universitário"", ""estoque"": 75 },
	          { ""codigoProduto"": 103, ""descricaoProduto"": ""Borracha Branca"", ""estoque"": 200 },
	          { ""codigoProduto"": 104, ""descricaoProduto"": ""Lápis Preto HB"", ""estoque"": 320 },
	          { ""codigoProduto"": 105, ""descricaoProduto"": ""Marcador de Texto Amarelo"", ""estoque"": 90 }
	        ]
        }";

        var doc = JsonDocument.Parse(json);
        var estoqueArray = doc.RootElement.GetProperty("estoque");

        int[] codigos = new int[estoqueArray.GetArrayLength()];
        string[] nomes = new string[estoqueArray.GetArrayLength()];
        int[] estoques = new int[estoqueArray.GetArrayLength()];

        int index = 0;
        foreach (var item in estoqueArray.EnumerateArray())
        {
            codigos[index] = item.GetProperty("codigoProduto").GetInt32();
            nomes[index] = item.GetProperty("descricaoProduto").GetString();
            estoques[index] = item.GetProperty("estoque").GetInt32();
            index++;
        }

        while (true)
        {
            Console.WriteLine("\n=== Movimentação de Estoque ===");

            Console.Write("Deseja realizar uma movimentação? (S/N): ");
            string continuar = Console.ReadLine().ToUpper();

            if (continuar == "N")
                break;

            Console.Write("\nInforme o código do produto: ");
            int codigoDigitado = int.Parse(Console.ReadLine());

            int pos = FindIndex(codigos, codigoDigitado);

            if (pos == -1)
            {
                Console.WriteLine("Produto não encontrado!");
                continue;
            }

            Console.WriteLine($"Produto: {nomes[pos]} (Estoque atual: {estoques[pos]})");

            Console.Write("Digite 'E' para Entrada ou 'S' para Saída: ");
            string tipo = Console.ReadLine().ToUpper();

            Console.Write("Quantidade: ");
            int quantidade = int.Parse(Console.ReadLine());

            if (tipo == "S" && quantidade > estoques[pos])
            {
                Console.WriteLine("\n❌ ERRO: Você tentou retirar mais do que existe no estoque!");
                Console.WriteLine($"Estoque disponível: {estoques[pos]} unidades");
                continue; // ignora a operação
            }

            if (tipo == "E")
                estoques[pos] += quantidade;
            else if (tipo == "S")
                estoques[pos] -= quantidade;
            else
            {
                Console.WriteLine("Tipo inválido!");
                continue;
            }

            int idMov = new Random().Next(1000, 9999);

            Console.WriteLine("\n=== Movimentação Registrada ===");
            Console.WriteLine($"ID Movimentação: {idMov}");
            Console.WriteLine($"Produto: {nomes[pos]}");
            Console.WriteLine($"Tipo: {(tipo == "E" ? "Entrada" : "Saída")}");
            Console.WriteLine($"Quantidade: {quantidade}");
            Console.WriteLine($"Estoque Final: {estoques[pos]}");
        }

        Console.WriteLine("\nSistema encerrado. Até mais!");
    }

    static int FindIndex(int[] codigos, int codigo)
    {
        for (int i = 0; i < codigos.Length; i++)
        {
            if (codigos[i] == codigo)
                return i;
        }
        return -1;
    }
}

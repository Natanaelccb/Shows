using System;
using System.Collections.Generic;

class Program
{
    static void Show(string mensagem)
    {
        Console.WriteLine(mensagem);
    }

    public static void Main(string[] args)
    {
        Show("Bem-vindo ao Show!");

        string seunome;
        string show;
        string local;
        int ingresso;
        int valorUnitario = 0;
        int valorTotal;

        // Lista de shows disponíveis
        List<string> shows = new List<string>
        {
            "ZÉ NETO E CRISTIANO",
            "HENRIQUE E JULIANO",
            "NATANZINHO",
            "AMADO BATISTA",
            "GUSTAVO MIOTO",
            "ANA CASTELA",
            "JORGE E MATHEUS",
            "MAIARA E MARAISA",
            "JOÃO BOSCO E VINÍCIUS",
            "FERRUGEM",
        };

        // Nome do comprador
        Console.WriteLine("\nDigite o seu nome:");
        seunome = Console.ReadLine();

        // Lista de shows disponíveis
        Console.WriteLine("\nShows disponíveis:");
        int contadorShow = 1;
        foreach (string s in shows)
        {
            Console.WriteLine($"{contadorShow} - {s}");
            contadorShow++;
        }

        // Escolha do show
        Console.WriteLine("\nSelecione o número do show:");
        int escolhaShow = int.Parse(Console.ReadLine());
        show = shows[escolhaShow - 1];

        // Lista de locais
        List<string> locais = new List<string>
        {
            "PISTA - R$ 10,00",
            "CAMAROTE - R$ 20,00"
        };

        Console.WriteLine("\nLocais disponíveis:");
        int contadorLocal = 1;
        foreach (string l in locais)
        {
            Console.WriteLine($"{contadorLocal} - {l}");
            contadorLocal++;
        }

        // Escolha do local
        Console.WriteLine("\nSelecione o número do local:");
        int escolhaLocal = int.Parse(Console.ReadLine());

        if (escolhaLocal == 1)
        {
            local = "PISTA";
            valorUnitario = 75;
        }
        else
        {
            local = "CAMAROTE";
            valorUnitario = 180;
        }

        // Quantidade de ingressos
        Console.WriteLine("\nDigite a quantidade de ingressos:");
        ingresso = int.Parse(Console.ReadLine());

        // Calcula o valor total
        valorTotal = ingresso * valorUnitario;

        // Validação do ingresso — qualquer número serve
        Console.WriteLine("\nDigite um número para validar a compra:");
        int codigoIngresso = int.Parse(Console.ReadLine());

        // Confirmação final
        Console.WriteLine("\n--- SUA COMPRA FOI CONFIRMADA ---");
        Console.WriteLine($"Nome: {seunome}");
        Console.WriteLine($"Show escolhido: {show}");
        Console.WriteLine($"Local escolhido: {local}");
        Console.WriteLine($"Quantidade de ingressos: {ingresso}");
        Console.WriteLine($"Preço unitário do ingresso: R$ {valorUnitario},00");
        Console.WriteLine($"Número de validação informado: {codigoIngresso}");
        Console.WriteLine($"Valor total da compra: R$ {valorTotal},00");
    }
}


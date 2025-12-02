﻿using CelularLab.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== 📱 Sistema de Celulares (POO / Abstração) ===\n");

Console.WriteLine("Escolha o tipo de smartphone:");
Console.WriteLine("1 - iPhone");
Console.WriteLine("2 - Nokia");
Console.Write("Opção: ");
string? opcao = Console.ReadLine();

Smartphone smartphone;

switch (opcao)
{
    case "1":
        smartphone = new Iphone(
            numero: "(11) 99999-0001",
            modelo: "iPhone 14 Pro",
            imei: "IPHONE-123456",
            memoria: 256
        );
        break;

    case "2":
        smartphone = new Nokia(
            numero: "(11) 98888-0002",
            modelo: "Nokia Tijolão Plus",
            imei: "NOKIA-654321",
            memoria: 32
        );
        break;

    default:
        Console.WriteLine("Opção inválida. Encerrando programa.");
        return;
}

// Exibir informações básicas
Console.WriteLine("\n=== Informações do aparelho ===");
Console.WriteLine($"Modelo: {smartphone.Modelo}");
Console.WriteLine($"Memória: {smartphone.Memoria} GB\n");

// Simular operações do celular
smartphone.Ligar();
smartphone.ReceberLigacao();

Console.Write("\nDigite o nome de um aplicativo para instalar: ");
string nomeApp = Console.ReadLine() ?? "WhatsApp";

Console.WriteLine();
smartphone.InstalarAplicativo(nomeApp);

Console.WriteLine("\n🧪 Demonstração concluída. Aqui você viu:");
Console.WriteLine("- Abstração (classe base Smartphone)");
Console.WriteLine("- Herança (Iphone e Nokia)");
Console.WriteLine("- Polimorfismo (InstalarAplicativo se comportando diferente por marca)");


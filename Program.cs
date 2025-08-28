// See https://aka.ms/new-console-template for more information

using System.Collections;

float? valorcompra;

Console.WriteLine("Insira valor da compra");
valorcompra = float.Parse(Console.ReadLine());

if (valorcompra >= 100)
    Console.WriteLine("Você ganhou desconto!");
else
    Console.WriteLine("Sem desconto disponível.");

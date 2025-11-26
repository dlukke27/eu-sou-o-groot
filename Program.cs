using System;

class Program
{
    static void Main()
    {
        Console.Clear();
        Console.WriteLine("        *** Eu sou Groot *** ");
        Console.WriteLine("Digite uma pergunta ou digite 'tchau' para sair");

        string LimpaEntrada(string texto)
        {
            return texto.Replace(".", "")
                         .Replace("!", "")
                         .Replace("?", "")
                         .Replace("@", "")
                         .Replace("*", "")
                         .Trim();
        }

        string pergunta = Console.ReadLine().ToLower();

        while (LimpaEntrada(pergunta) != "tchau")
        {
            Console.WriteLine("                                     Eu sou Groot.");
            pergunta = Console.ReadLine().ToLower();
        }

        Console.WriteLine("                                     Eu sou Groot!");
    }
}
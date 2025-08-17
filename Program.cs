using Funcoes.Models;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        // Teste 1: Números únicos
        List<int> lista = new List<int> { 1, 2, 2, 3, 4, 4, 5 }; //alterações podem ser realizadas nesta linha para testes
        var unicos = FuncoesUteis.ObterNumerosUnicos(lista);
        Console.WriteLine("\nFunção: recebe uma lista de números e retorna apenas os que não se repetem.\n");
        Console.WriteLine($"Entrada: " + string.Join(", ", lista) + "\nSaída: " + string.Join(", ", unicos) + "\n");
        Console.WriteLine("--------------------------- \n");

        // Teste 2: Validação de e-mail
        string email = "usuario@dominio.com"; //alterações podem ser realizadas nesta linha para testes
        Console.WriteLine("Função: validar e-mails com condição de existência e posições dos caracteres '@' e '.'.\n");
        Console.WriteLine($"Entrada: {email} \nSaída: {(FuncoesUteis.ValidarEmail(email) ? "Válido." : "Inválido.")}\n");
        Console.WriteLine("--------------------------- \n");

        // Teste 3: Soma até N
        int n = 5; //alterações podem ser realizadas nesta linha para testes
        Console.WriteLine("Função: receber um número N e retornar a soma de todos os números de 1 até N.\n");
        Console.WriteLine($"Entrada: {n} \nSaída {n} = {FuncoesUteis.SomarAteN(n)}.\n");
        Console.WriteLine("------------- \n");

        // Teste 4: Inversão de String
        string texto = "even3"; //alterações podem ser realizadas nesta linha para testes
        Console.WriteLine("Função: receber uma string e retornar sua versão invertida.\n");
        Console.WriteLine($"Entrada: {texto} \nSaída: {FuncoesUteis.InverterTexto(texto)}\n");
        Console.WriteLine("------------- \n");

    }
}
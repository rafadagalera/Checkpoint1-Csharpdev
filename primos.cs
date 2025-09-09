using System;

class Program
{
    static void Main()
    {
        Console.Write("Informe um número natural: ");

        int numero;
        if (!int.TryParse(Console.ReadLine(), out numero) || numero < 1)
        {
            Console.WriteLine("Entrada inválida. Digite um número natural.");
            return;
        }

        bool ePrimo = VerificarPrimo(numero);

        if (ePrimo)
            Console.WriteLine("O número " + numero + " é primo.");
        else
            Console.WriteLine("O número " + numero + " não é primo.");
    }

    static bool VerificarPrimo(int n)
    {
        if (n < 2) return false;

        for (int divisor = 2; divisor <= Math.Sqrt(n); divisor++)
        {
            if (n % divisor == 0)
                return false;
        }

        return true;
    }
}
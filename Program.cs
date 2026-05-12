using System;
using System.Collections.Generic;

class Currency
{
    public string Code { get; set; }
    public string Name { get; set; }
    public double RateToPLN { get; set; }

    public Currency(string code, string name, double rateToPLN)
    {
        Code = code;
        Name = name;
        RateToPLN = rateToPLN;
    }
}

class CurrencyConverter
{
    public static Dictionary<string, Currency> currencies =
        new Dictionary<string, Currency>()
    {
        { "PLN", new Currency("PLN", "Polski zloty", 1.0) },
        { "USD", new Currency("USD", "Dolar", 3.98) },
        { "EUR", new Currency("EUR", "Euro", 4.30) },
        { "GBP", new Currency("GBP", "Funt", 5.00) },
        { "CHF", new Currency("CHF", "Frank", 4.50) },
        { "JPY", new Currency("JPY", "Jen", 0.027) }
    };

    public static double Convert(double amount, string fromCode, string toCode)
    {
        fromCode = fromCode.ToUpper();
        toCode = toCode.ToUpper();

        if (!currencies.ContainsKey(fromCode) || !currencies.ContainsKey(toCode))
        {
            throw new InvalidOperationException("Niepoprawny kod waluty!");
        }

        double fromRate = currencies[fromCode].RateToPLN;
        double toRate = currencies[toCode].RateToPLN;

        return amount * (fromRate / toRate);
    }
}

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            try
            {
                Console.Write("Podaj kwote: ");
                double amount = Convert.ToDouble(Console.ReadLine());

                Console.Write("Z jakiej waluty: ");
                string from = Console.ReadLine();

                Console.Write("Na jaka walute: ");
                string to = Console.ReadLine();

                double result = CurrencyConverter.Convert(amount, from, to);

                Console.WriteLine("Wynik: " + Math.Round(result, 2) + " " + to.ToUpper());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Blad: " + ex.Message);
            }

            Console.WriteLine("q - wyjsc, inny klawisz - dalej");

            string choice = Console.ReadLine();

            if (choice.ToLower() == "q")
            {
                break;
            }

            Console.Clear();
        }
    }
}
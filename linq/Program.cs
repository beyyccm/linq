using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Random rnd = new Random();
        List<int> numbers = new List<int>();

        for (int i = 0; i < 10; i++)
        {
            numbers.Add(rnd.Next(-50, 50));
        }

        Console.WriteLine("Oluşturulan Liste:");
        Console.WriteLine(string.Join(", ", numbers));

        var evenNumbers = numbers.Where(n => n % 2 == 0);
        Console.WriteLine("\nÇift Sayılar:");
        Console.WriteLine(string.Join(", ", evenNumbers));

        var oddNumbers = numbers.Where(n => n % 2 != 0);
        Console.WriteLine("\nTek Sayılar:");
        Console.WriteLine(string.Join(", ", oddNumbers));

        var negativeNumbers = numbers.Where(n => n < 0);
        Console.WriteLine("\nNegatif Sayılar:");
        Console.WriteLine(string.Join(", ", negativeNumbers));

        var positiveNumbers = numbers.Where(n => n > 0);
        Console.WriteLine("\nPozitif Sayılar:");
        Console.WriteLine(string.Join(", ", positiveNumbers));

        var between15And22 = numbers.Where(n => n > 15 && n < 22);
        Console.WriteLine("\n15'ten büyük ve 22'den küçük sayılar:");
        Console.WriteLine(string.Join(", ", between15And22));

        var squares = numbers.Select(n => n * n);
        Console.WriteLine("\nSayıların Kareleri:");
        Console.WriteLine(string.Join(", ", squares));
    }
}


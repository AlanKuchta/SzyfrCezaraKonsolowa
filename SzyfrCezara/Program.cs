using System;

public class Program
{
    static string Encrypt(string plainText, int key)
    {
        string result = "";
        key = key % 26;

        foreach (char c in plainText)
        {
            if (c == ' ')
            {
                result += ' ';
            }
            else if (c >= 'a' && c <= 'z')
            {
                int shifted = c + key;

                if (shifted > 'z')
                    shifted -= 26;
                if (shifted < 'a')
                    shifted += 26;

                result += (char)shifted;
            }
            else
            {
                result += c;
            }
        }
        return result;
    }
    public static void Main()
    {
        Console.Write("Podaj tekst (małe litery i spacje): ");
        string plainText = Console.ReadLine();

        Console.Write("Podaj klucz szyfrujący (liczba całkowita): ");
        int key;
        if (!int.TryParse(Console.ReadLine(), out key))
        {
            key = 0;
        }

        string encrypted = Encrypt(plainText, key);
        Console.WriteLine($"Tekst zaszyfrowany: {encrypted}");
    }
}


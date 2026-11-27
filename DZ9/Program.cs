using System;

namespace Lab10
{
    public interface ICipher
    {
        string Encode(string input);
        string Decode(string input);
    }

    public class ACipher : ICipher
    {
        public string Encode(string input)
        {
            char[] chars = input.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                chars[i] = (char)(chars[i] + 1);
            }
            return new string(chars); 
        }

        public string Decode(string input)
        {
            char[] chars = input.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                chars[i] = (char)(chars[i] - 1);
            }
            return new string(chars);
        }
    }

    public class BCipher : ICipher
    {
        public string Encode(string input)
        {
            char[] chars = input.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (char.IsLetter(chars[i]))
                {
                    char baseChar = char.IsUpper(chars[i]) ? 'A' : 'a';
                    chars[i] = (char)(baseChar + ('Z' - char.ToUpper(chars[i])));
                }
            }
            return new string(chars);
        }

        public string Decode(string input)
        {
            return Encode(input);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Упражнение 10.1 ---");

            ICipher aCipher = new ACipher();
            ICipher bCipher = new BCipher();

            Console.WriteLine("Введите что-нибудь");
            string testString = Console.ReadLine();

            Console.WriteLine($"Оригинал: {testString}");

            string encodedA = aCipher.Encode(testString);
            Console.WriteLine($"ACipher Encode: {encodedA}");
            Console.WriteLine($"ACipher Decode: {aCipher.Decode(encodedA)}");

            string encodedB = bCipher.Encode(testString);
            Console.WriteLine($"BCipher Encode: {encodedB}");
            Console.WriteLine($"BCipher Decode: {bCipher.Decode(encodedB)}");
        }
    }
}
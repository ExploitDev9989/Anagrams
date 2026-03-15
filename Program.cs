using System;

namespace Anagrams
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your first word : ");
            string s = Console.ReadLine();
            Console.WriteLine("Enter your second word : ");
            string t = Console.ReadLine();

            
            Console.WriteLine(IsAnagram(s, t));

        }
        static bool IsAnagram (string s, string t)
        {
            if (s.Length != t.Length)
            {
                return false;
            }

            char[] sChars = s.ToCharArray();
            char[] tChars = t.ToCharArray();
            Array.Sort(sChars);
            Array.Sort(tChars);
            return new string(sChars) == new string(tChars);




        }
    }
}

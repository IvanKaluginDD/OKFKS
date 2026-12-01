using System;

namespace Namespace
{
    static class Program
    {
        static void Main()
        {
            bool isActive = true;
            if (isActive)
            {
                Console.WriteLine("Test");
            }

            string str1 = "Тест";
            string str2 = "тест";
            if (str1.Equals(str2, StringComparison.CurrentCultureIgnoreCase))
            {
                Console.WriteLine("Test");
            }

            int[] data = Array.Empty<int>();
            Console.WriteLine(data.Length);
        }
    }
}
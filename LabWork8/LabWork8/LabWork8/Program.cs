using System;
using System.Runtime.CompilerServices; // Добавлено для управления оптимизацией

namespace LabWork8
{
    class Program
    {
        private static readonly string SecretPassword = "MySuperSecretPassword123";

        static void Main(string[] args)
        {
            Console.Write("Введите пароль: ");
            string input = Console.ReadLine();

            if (input == SecretPassword)
            {
                Console.WriteLine("ACCESS_GRANTED");
            }
            else
            {
                Console.WriteLine("ACCESS_DENIED");
            }

            MyClass.SomeMethod();
        }
    }

    public class MyClass
    {
        private static readonly string repeatPassword = "1234";

            [MethodImpl(MethodImplOptions.NoInlining)]
        public static void SomeMethod()
        {
            if (Console.ReadLine() == repeatPassword)
            {
                Console.WriteLine("ACCESS_GRANTED");
            }
            else
            {
                Console.WriteLine("ACCESS_DENIED");
            }
        }
    }
}
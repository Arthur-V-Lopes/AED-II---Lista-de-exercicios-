using System;

namespace Lista03
{
    public class Facil
    {
        public static void Executar()
        {
            Console.WriteLine("--- Nível Fácil ---");
            Console.WriteLine("1. Nome 100x");
            Console.WriteLine("2. Pares 1-100");
            Console.WriteLine("3. Triângulo");
            Console.WriteLine("4. Fibonacci (30)");
            Console.Write("Escolha: ");
            
            var op = Console.ReadLine();
            switch(op)
            {
                case "1": Exercicio01(); break;
                case "2": Exercicio02(); break;
                case "3": Exercicio03(); break;
                case "4": Exercicio04(); break;
                default: Console.WriteLine("Opção inválida"); break;
            }
        }

        static void Exercicio01()
        {
            Console.Write("Digite seu nome: ");
            string nome = Console.ReadLine();
            for (int i = 0; i < 100; i++) Console.WriteLine($"{i+1}: {nome}");
        }

        static void Exercicio02()
        {
            for (int i = 1; i <= 100; i++)
            {
                if (i % 2 == 0) Console.Write($"{i} ");
            }
            Console.WriteLine();
        }

        static void Exercicio03()
        {
            // Triângulo de asteriscos
            // *
            // **
            // ***
            // ****
            for (int i = 1; i <= 4; i++)
            {
                Console.WriteLine(new string('*', i));
            }
        }

        static void Exercicio04()
        {
            Console.WriteLine("Fibonacci (30 primeiros):");
            long a = 0, b = 1;
            Console.Write($"{a} {b}");
            
            for(int i = 2; i < 30; i++)
            {
                long temp = a + b;
                Console.Write($" {temp}");
                a = b;
                b = temp;
            }
            Console.WriteLine();
        }
    }
}

using System;

namespace Lista01
{
    public class Repeticao
    {
        public static void Exercicio05()
        {
            Console.WriteLine("\n--- Tabuada ---");
            for (int i = 1; i <= 10; i++) {
                for (int j = 1; j <= 10; j++) Console.WriteLine($"{i} x {j} = {i * j}");
                Console.WriteLine("---");
            }
        }
        public static void Exercicio06()
        {
            Console.Write("Número: ");
            string entrada = Console.ReadLine();
            Console.WriteLine($"Dígitos: {entrada.Length}");
        }
        public static void Exercicio07()
        {
            int codigo;
            Console.Write("Código (-1 sai): ");
            codigo = int.Parse(Console.ReadLine());
            while (codigo != -1) {
                Console.WriteLine($"Lido: {codigo}");
                Console.Write("Código: ");
                codigo = int.Parse(Console.ReadLine());
            }
        }
        public static void Exercicio08()
        {
            Console.Write("Termos Fibonacci: ");
            int n = int.Parse(Console.ReadLine());
            int a = 0, b = 1;
            Console.Write($"{a} {b}");
            for (int i = 2; i < n; i++) {
                int temp = a + b;
                Console.Write($" {temp}");
                a = b; b = temp;
            }
            Console.WriteLine();
        }
        public static void Exercicio09()
        {
            Console.WriteLine("Executando loop aninhado...");
            for (int i = 2; i <= 8; i += 2)
                for (int j = i; j <= 4; j++)
                    for (int k = 1; k <= j; k++)
                        Console.WriteLine($"{i}, {j}, {k}");
        }
        public static void Exercicio10()
        {
            Console.Write("Aporte mensal: "); double aporte = double.Parse(Console.ReadLine());
            Console.Write("Juros % mensal: "); double taxa = double.Parse(Console.ReadLine()) / 100.0;
            double saldo = 0;
            for (int m = 1; m <= 12; m++) { saldo += aporte; saldo += saldo * taxa; }
            Console.WriteLine($"Saldo após 1 ano: {saldo:F2}");
        }
        public static void Exercicio11()
        {
            Console.Write("Número para raiz: "); double num = double.Parse(Console.ReadLine());
            double est = num / 2.0;
            while (Math.Abs((est * est) - num) > 0.0001) est = (est + (num / est)) / 2.0;
            Console.WriteLine($"Raiz aproximada: {est}");
        }
    }
}

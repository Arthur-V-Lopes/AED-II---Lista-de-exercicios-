using System;

namespace Lista01
{
    public class Basicos
    {
        public static void Exercicio01()
        {
            Console.WriteLine("--- Exercício 01: Equação de 2º Grau ---");
            Console.Write("Informe a: "); double a = double.Parse(Console.ReadLine());
            Console.Write("Informe b: "); double b = double.Parse(Console.ReadLine());
            Console.Write("Informe c: "); double c = double.Parse(Console.ReadLine());
            double delta = Math.Pow(b, 2) - 4 * a * c;
            if (delta < 0) Console.WriteLine("Delta negativo. Sem raízes reais.");
            else {
                double r1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double r2 = (-b - Math.Sqrt(delta)) / (2 * a);
                Console.WriteLine($"Raiz 1: {r1}\nRaiz 2: {r2}");
            }
        }
        public static void Exercicio02()
        {
            Console.WriteLine("\n--- Exercício 02: Distância 3D ---");
            Console.Write("x1: "); double x1 = double.Parse(Console.ReadLine());
            Console.Write("y1: "); double y1 = double.Parse(Console.ReadLine());
            Console.Write("z1: "); double z1 = double.Parse(Console.ReadLine());
            Console.Write("x2: "); double x2 = double.Parse(Console.ReadLine());
            Console.Write("y2: "); double y2 = double.Parse(Console.ReadLine());
            Console.Write("z2: "); double z2 = double.Parse(Console.ReadLine());
            double distancia = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2) + Math.Pow(z2 - z1, 2));
            Console.WriteLine($"A distância é: {distancia}");
        }
        public static void Exercicio03()
        {
            Console.WriteLine("\n--- Exercício 03: Correção do Bug ---");
            Console.WriteLine("Erro original: divisão inteira 1/2 resulta em 0.");
            double x1 = 10, y1 = 20, x2 = 30, y2 = 40;
            double distancia = Math.Pow(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2), 1.0 / 2.0);
            Console.WriteLine($"Distância corrigida: {distancia}");
        }
        public static void Exercicio04()
        {
            Console.WriteLine("\n--- Exercício 04: Produtos e Descontos ---");
            Console.Write("Preço: "); double preco = double.Parse(Console.ReadLine());
            Console.Write("Qtd: "); int qtd = int.Parse(Console.ReadLine());
            double desconto = qtd <= 10 ? 0 : (qtd <= 20 ? 0.10 : (qtd <= 50 ? 0.20 : 0.25));
            Console.WriteLine($"Total a pagar: R$ {(preco * qtd * (1 - desconto)):F2}");
        }
    }
}

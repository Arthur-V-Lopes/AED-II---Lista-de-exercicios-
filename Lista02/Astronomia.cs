using System;
using System.Collections.Generic;
using System.Linq;

namespace Lista02.Q2
{
    public class CorpoCeleste
    {
        public string Nome { get; set; } // Adicionei Nome para facilitar a identificação
        public double Massa { get; set; }
        public double Densidade { get; set; }
        public double PosicaoX { get; set; }
        public double PosicaoY { get; set; }

        // Construtor para facilitar
        public CorpoCeleste(string nome, double massa, double densidade, double x, double y)
        {
            Nome = nome; Massa = massa; Densidade = densidade; PosicaoX = x; PosicaoY = y;
        }

        // Cálculo do Raio
        // Densidade = Massa / Volume  =>  Volume = Massa / Densidade
        // Volume Esfera = (4/3) * pi * r^3
        // r = RaizCubica( (3 * Volume) / (4 * pi) )
        public double CalcularRaio()
        {
            if (Densidade <= 0) return 0;
            double volume = Massa / Densidade;
            double r3 = (3 * volume) / (4 * Math.PI);
            return Math.Pow(r3, 1.0 / 3.0); // Raiz cúbica
        }
    }

    public class SistemaSolar
    {
        public static void Executar()
        {
            List<CorpoCeleste> corpos = new List<CorpoCeleste>();
            Console.WriteLine("--- Cadastro de Corpos Celestes (Total: 10) ---");
            Console.WriteLine("Dica: Para teste rápido, digite valores aleatórios.");

            // Loop para 10 corpos (reduza o i < 10 para i < 2 se quiser testar rápido)
            for (int i = 1; i <= 10; i++)
            {
                try 
                {
                    Console.WriteLine($"\nCorpo #{i}:");
                    Console.Write("Nome: "); string nome = Console.ReadLine();
                    Console.Write("Massa: "); double massa = double.Parse(Console.ReadLine());
                    Console.Write("Densidade: "); double dens = double.Parse(Console.ReadLine());
                    Console.Write("Posição X: "); double x = double.Parse(Console.ReadLine());
                    Console.Write("Posição Y: "); double y = double.Parse(Console.ReadLine());

                    corpos.Add(new CorpoCeleste(nome, massa, dens, x, y));
                }
                catch 
                {
                    Console.WriteLine("Valor inválido. Tente novamente este corpo.");
                    i--;
                }
            }

            // Lógica de Análise
            if (corpos.Count > 0)
            {
                // 1. Maior Massa
                var maiorMassa = corpos.OrderByDescending(c => c.Massa).First();
                
                // 2. Maior Raio
                var maiorRaio = corpos.OrderByDescending(c => c.CalcularRaio()).First();

                // 3. Mais distantes no Eixo X
                // A maior distância no eixo X é simplesmente a diferença entre o menor X e o maior X
                var menorX = corpos.OrderBy(c => c.PosicaoX).First();
                var maiorX = corpos.OrderByDescending(c => c.PosicaoX).First();
                double distanciaX = Math.Abs(maiorX.PosicaoX - menorX.PosicaoX);

                Console.WriteLine("\n=== RESULTADOS ===");
                Console.WriteLine($"Maior Massa: {maiorMassa.Nome} ({maiorMassa.Massa})");
                Console.WriteLine($"Maior Raio: {maiorRaio.Nome} (Raio aprox: {maiorRaio.CalcularRaio():F2})");
                Console.WriteLine($"Mais distantes (Eixo X): {menorX.Nome} e {maiorX.Nome} (Distância: {distanciaX})");
            }
        }
    }
}

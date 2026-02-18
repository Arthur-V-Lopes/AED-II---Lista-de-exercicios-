using System;
using System.Collections.Generic;
using System.Linq;

namespace Lista03.Medio
{
    // --- EXERCÍCIO 1: Retângulo ---
    public class Retangulo
    {
        public double Base { get; set; }
        public double Altura { get; set; }
        public double Area => Base * Altura; // Propriedade somente leitura

        public void ExibirDados()
        {
            Console.WriteLine($"Base: {Base} | Altura: {Altura} | Área: {Area:F2}");
        }
    }

    // --- EXERCÍCIO 2: Ponto ---
    public class Ponto
    {
        public int X { get; set; }
        public int Y { get; set; }

        // Construtor 1: Sem parâmetros (0,0)
        public Ponto() 
        { 
            X = 0; Y = 0; 
        }

        // Construtor 2: Recebe X e Y
        public Ponto(int x, int y) 
        { 
            X = x; Y = y; 
        }

        // Construtor 3: Baseado em outro ponto
        public Ponto(Ponto outro) 
        { 
            X = outro.X; Y = outro.Y; 
        }

        public override string ToString() => $"({X}, {Y})";
    }

    // --- EXERCÍCIO 3: Pessoa ---
    public class Pessoa
    {
        public string Nome { get; set; }
        public int Idade { get; set; }

        public Pessoa() { }
        public Pessoa(string nome, int idade) { Nome = nome; Idade = idade; }

        public void ExibirDados()
        {
            Console.WriteLine($"Nome: {Nome}, Idade: {Idade}");
        }
    }

    // --- EXERCÍCIO 4: Animais ---
    public class Animal
    {
        public string Nome { get; set; }
        private string tipo;

        public string Tipo
        {
            get { return tipo; }
            set 
            {
                string entrada = value.ToLower().Trim();
                if (entrada == "cachorro" || entrada == "gato" || entrada == "peixe")
                {
                    tipo = entrada;
                }
                else
                {
                    tipo = "peixe"; // Padrão definido no enunciado
                }
            }
        }
    }

    public class ExecutorMedio
    {
        public static void Executar()
        {
            Console.WriteLine("--- Nível Médio ---");
            Console.WriteLine("1. Retângulo");
            Console.WriteLine("2. Ponto (Construtores)");
            Console.WriteLine("3. Maior Idade");
            Console.WriteLine("4. Contagem Animais");
            Console.Write("Escolha: ");
            var op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    Console.Write("Base: "); double b = double.Parse(Console.ReadLine());
                    Console.Write("Altura: "); double a = double.Parse(Console.ReadLine());
                    var ret = new Retangulo { Base = b, Altura = a };
                    ret.ExibirDados();
                    break;
                case "2":
                    var p1 = new Ponto();
                    var p2 = new Ponto(10, 20);
                    var p3 = new Ponto(p2);
                    Console.WriteLine($"P1: {p1} | P2: {p2} | P3 (cópia P2): {p3}");
                    break;
                case "3":
                    List<Pessoa> pessoas = new List<Pessoa>();
                    for(int i=0; i<3; i++)
                    {
                        Console.WriteLine($"Pessoa {i+1}:");
                        Console.Write("Nome: "); string n = Console.ReadLine();
                        Console.Write("Idade: "); int id = int.Parse(Console.ReadLine());
                        pessoas.Add(new Pessoa(n, id));
                    }
                    var maisVelha = pessoas.OrderByDescending(p => p.Idade).First();
                    Console.WriteLine("Pessoa mais velha:");
                    maisVelha.ExibirDados();
                    break;
                case "4":
                    int c = 0, g = 0, p = 0;
                    for(int i=0; i<5; i++)
                    {
                        Console.Write($"Animal {i+1} (Nome): "); string nomeAni = Console.ReadLine();
                        Console.Write($"Tipo (Cachorro/Gato/Peixe): "); string tipoAni = Console.ReadLine();
                        
                        var animal = new Animal { Nome = nomeAni, Tipo = tipoAni };
                        
                        if (animal.Tipo == "cachorro") c++;
                        else if (animal.Tipo == "gato") g++;
                        else p++;
                    }
                    Console.WriteLine($"Cachorros: {c} | Gatos: {g} | Peixes: {p}");
                    break;
            }
        }
    }
}

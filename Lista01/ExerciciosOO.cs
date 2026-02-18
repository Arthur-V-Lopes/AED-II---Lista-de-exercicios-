using System;
using System.Collections.Generic;
using System.Linq;

namespace Lista01.OO
{
    // --- EXERCÍCIO 19: Supermercado ---
    public class Produto {
        public string Nome { get; set; }
        public double Preco { get; set; }
        public int Estoque { get; set; }
        public Produto(string n, double p, int e) { Nome=n; Preco=p; Estoque=e; }
    }
    public class ItemPedido {
        public Produto Produto { get; set; }
        public int Quantidade { get; set; }
        public ItemPedido(Produto p, int q) { Produto=p; Quantidade=q; }
        public double Subtotal => Produto.Preco * Quantidade;
    }
    public class Pedido {
        private List<ItemPedido> itens = new List<ItemPedido>();
        public void AddItem(Produto p, int qtd) {
            if (p.Estoque >= qtd) {
                itens.Add(new ItemPedido(p, qtd));
                p.Estoque -= qtd;
            } else Console.WriteLine($"Estoque insuficiente de {p.Nome}");
        }
        public double Total => itens.Sum(i => i.Subtotal);
    }

    // --- EXERCÍCIO 20: Agenda ---
    public class Contato {
        public string Nome { get; set; }
        public string Telefone { get; set; }
    }
    public class Agenda {
        private List<Contato> contatos = new List<Contato>();
        public void Adicionar(string nome, string tel) => contatos.Add(new Contato { Nome=nome, Telefone=tel });
        public void Listar() {
            Console.WriteLine("--- Contatos ---");
            foreach(var c in contatos) Console.WriteLine($"{c.Nome}: {c.Telefone}");
        }
    }

    // --- EXERCÍCIO 21: Livros ---
    public class Pessoa { public string Nome { get; set; } }
    public class Livro { public string Titulo { get; set; } public bool Disponivel { get; set; } = true; }
    public class Emprestimo {
        public void Realizar(Pessoa p, Livro l) {
            if(l.Disponivel) {
                l.Disponivel = false;
                Console.WriteLine($"{p.Nome} pegou '{l.Titulo}'");
            } else Console.WriteLine($"'{l.Titulo}' indisponível.");
        }
    }

    // --- EXERCÍCIO 22: Árvore Genealógica ---
    public class PessoaFamilia {
        public string Nome { get; set; }
        public PessoaFamilia Pai { get; set; }
        public PessoaFamilia Mae { get; set; }
        public void Imprimir() {
            Console.WriteLine($"Nome: {Nome}");
            if(Pai!=null) Console.WriteLine($"  Pai: {Pai.Nome}");
            if(Mae!=null) Console.WriteLine($"  Mãe: {Mae.Nome}");
        }
    }

    // --- EXERCÍCIO 23: Geometria ---
    public abstract class FiguraGeometrica { public abstract double Area(); }
    public class Quadrado : FiguraGeometrica { 
        public double Lado { get; set; }
        public override double Area() => Lado * Lado; 
    }
    public class Retangulo : FiguraGeometrica { 
        public double Base { get; set; } public double Altura { get; set; }
        public override double Area() => Base * Altura; 
    }
    public class Triangulo : FiguraGeometrica { 
        public double Base { get; set; } public double Altura { get; set; }
        public override double Area() => (Base * Altura)/2; 
    }
    public class Circulo : FiguraGeometrica { 
        public double Raio { get; set; }
        public override double Area() => Math.PI * Math.Pow(Raio, 2); 
    }
}

using System;
using System.Collections.Generic;

namespace Lista03.Dificil
{
    // --- EXERCÍCIO 1: Lâmpada ---
    public class Lampada
    {
        public bool Ligada { get; private set; }
        public bool Queimada { get; private set; }
        public int Potencia { get; set; }
        public int Voltagem { get; set; }

        public void Ligar()
        {
            if (Queimada) return; // Se está queimada, não acende

            // Chance de 15% de queimar
            Random rand = new Random();
            if (rand.Next(1, 101) <= 15)
            {
                Queimada = true;
                Ligada = false;
                Console.WriteLine("POW! A lâmpada queimou ao ligar.");
            }
            else
            {
                Ligada = true;
            }
        }

        public void Desligar()
        {
            if (!Queimada) Ligada = false;
        }

        public void Observar()
        {
            string estado = Queimada ? "Queimada" : (Ligada ? "Ligada" : "Desligada");
            Console.WriteLine($"Lâmpada: {estado} | {Potencia}W | {Voltagem}V");
        }
    }

    // --- EXERCÍCIO 2: Conta Bancária Completa ---
    public class Extrato
    {
        public DateTime Data { get; set; }
        public double Valor { get; set; } // Positivo ou Negativo

        public Extrato(double valor)
        {
            Data = DateTime.Now;
            Valor = valor;
        }

        public override string ToString() => $"{Data}: R$ {Valor:F2}";
    }

    public class Cartao
    {
        public string Numero { get; set; }
        public string Validade { get; set; }
    }

    public class Conta
    {
        public string NomeCliente { get; private set; }
        public string NumeroConta { get; private set; }
        public double Saldo { get; private set; }
        public Cartao CartaoVinculado { get; set; }

        // Vetor de 1000 posições conforme enunciado
        private Extrato[] historico = new Extrato[1000];
        private int indiceExtrato = 0;

        public Conta(string nome, string numero, double saldoInicial)
        {
            NomeCliente = nome;
            NumeroConta = numero;
            Saldo = saldoInicial;
            RegistrarExtrato(saldoInicial); // Depósito inicial
        }

        private void RegistrarExtrato(double valor)
        {
            if (indiceExtrato < 1000)
            {
                historico[indiceExtrato] = new Extrato(valor);
                indiceExtrato++;
            }
        }

        public void Depositar(double valor)
        {
            if (valor > 0)
            {
                Saldo += valor;
                RegistrarExtrato(valor);
                Console.WriteLine("Depósito realizado.");
            }
        }

        public void Sacar(double valor)
        {
            if (valor <= Saldo)
            {
                Saldo -= valor;
                RegistrarExtrato(-valor); // Valor negativo no extrato
                Console.WriteLine("Saque realizado.");
            }
            else
            {
                Console.WriteLine("Saldo insuficiente.");
            }
        }

        public void SacarComCartao(double valor, string numCartao, string validade)
        {
            if (CartaoVinculado != null && 
                CartaoVinculado.Numero == numCartao && 
                CartaoVinculado.Validade == validade)
            {
                Sacar(valor);
            }
            else
            {
                Console.WriteLine("Dados do cartão inválidos ou cartão não vinculado.");
            }
        }

        public void ImprimirRelatorio()
        {
            Console.WriteLine($"\n--- Relatório Conta {NumeroConta} ---");
            Console.WriteLine($"Titular: {NomeCliente}");
            Console.WriteLine($"Saldo Atual: R$ {Saldo:F2}");
            Console.WriteLine("Extrato:");
            for (int i = 0; i < indiceExtrato; i++)
            {
                Console.WriteLine($"  {historico[i]}");
            }
        }
    }

    public class ExecutorDificil
    {
        public static void Executar()
        {
            Console.WriteLine("--- Nível Difícil ---");
            Console.WriteLine("1. Lâmpada (c/ queima aleatória)");
            Console.WriteLine("2. Banco (Contas, Extrato e Cartão)");
            Console.Write("Escolha: ");
            var op = Console.ReadLine();

            if (op == "1")
            {
                Lampada l = new Lampada { Potencia = 60, Voltagem = 220 };
                l.Observar();
                Console.WriteLine("Tentando ligar...");
                l.Ligar();
                l.Observar();
            }
            else if (op == "2")
            {
                // Criando 3 contas para teste
                Conta c1 = new Conta("Corona", "001", 1000);
                c1.CartaoVinculado = new Cartao { Numero = "1234", Validade = "12/30" };
                
                Conta c2 = new Conta("João", "002", 500);
                Conta c3 = new Conta("Maria", "003", 2000);

                // Operações
                c1.Depositar(500);
                c1.Sacar(200);
                Console.WriteLine("Tentando saque com cartão na conta do Corona...");
                c1.SacarComCartao(100, "1234", "12/30"); // Sucesso
                c1.SacarComCartao(50, "0000", "00/00");  // Falha

                c2.Depositar(100);
                c3.Sacar(1000);

                // Relatórios
                c1.ImprimirRelatorio();
                c2.ImprimirRelatorio();
                c3.ImprimirRelatorio();
            }
        }
    }
}

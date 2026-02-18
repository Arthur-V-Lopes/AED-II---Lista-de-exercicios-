using System;

namespace Lista02.Q1
{
    public class Veiculo
    {
        // Atributos básicos
        public int QtdOcupantes { get; set; }
        public int QtdRodas { get; set; }
        public float CapacidadeTanque { get; set; } // em Litros
        public float NivelTanque { get; set; }      // em % (0 a 100)
        
        // Métodos de acesso explícitos pedidos no enunciado
        private float consumoMedio;
        public float ConsumoMedio 
        { 
            get { return consumoMedio; }
            set { consumoMedio = value; }
        }

        private float quilometragemAtual;
        public float QuilometragemAtual
        {
            get { return quilometragemAtual; }
            set { quilometragemAtual = value; }
        }

        // Autonomia: (Litros no tanque) * (Km por Litro)
        // Litros no tanque = Capacidade * (Nivel / 100)
        public float Autonomia => (CapacidadeTanque * (NivelTanque / 100.0f)) * ConsumoMedio;
    }

    public class Carro : Veiculo
    {
        public string Modelo { get; set; }
        public int QtdPortas { get; set; }

        // Construtor Default
        public Carro() 
        {
        }

        // Construtor Completo
        public Carro(string modelo, int portas, int ocupantes, int rodas, float capTanque, float nivel, float consumo, float km)
        {
            this.Modelo = modelo;
            this.QtdPortas = portas;
            this.QtdOcupantes = ocupantes;
            this.QtdRodas = rodas;
            this.CapacidadeTanque = capTanque;
            this.NivelTanque = nivel;
            this.ConsumoMedio = consumo;
            this.QuilometragemAtual = km;
        }

        public float Percorrer(float qtdQuilometros)
        {
            float novaKm = this.QuilometragemAtual + qtdQuilometros;

            // Tratamento do limite de 999.999 Km
            if (novaKm > 999999f)
            {
                Console.WriteLine("AVISO: O odômetro atingiu o limite de 999.999 Km!");
                this.QuilometragemAtual = 999999f;
            }
            else
            {
                this.QuilometragemAtual = novaKm;
                
                // Opcional: Reduzir combustível ao andar? 
                // O enunciado foca em atualizar a KM, mas para autonomia fazer sentido,
                // o ideal seria reduzir o tanque. Como não foi pedido explicitamente, 
                // mantivemos apenas a atualização da KM conforme solicitado.
            }

            return this.QuilometragemAtual;
        }
    }
}

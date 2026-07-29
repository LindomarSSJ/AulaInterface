using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio5
{
    internal class Carro : ITransporte
    {
        public void IniciarViagem(string destino)
        {
            Console.WriteLine($"[Carro] Ligando o motor e ajustando o GPS para {destino}. Boa viagem!");
        }

        public void FinalizarViagem()
        {
            Console.WriteLine("[Carro] Estacionando o carro e desligando o motor. Viagem concluída.");
        }
    }
}

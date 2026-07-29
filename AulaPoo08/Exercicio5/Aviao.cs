using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio5
{
    internal class Aviao : ITransporte
    {
        public void IniciarViagem(string destino)
        {
            Console.WriteLine($"[Avião] Check-in feito e decolagem autorizada com destino a {destino}. Apertar cintos!");
        }

        public void FinalizarViagem()
        {
            Console.WriteLine("[Avião] Pouso realizado com sucesso. Desembarque de passageiros liberado.");
        }
    }
}

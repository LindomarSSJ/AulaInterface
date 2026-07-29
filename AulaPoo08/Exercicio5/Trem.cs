using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio5
{
    internal class Trem : ITransporte
    {
        public void IniciarViagem(string destino)
        {
            Console.WriteLine($"[Trem] Portas fechadas e locomotiva partindo pela ferrovia rumo a {destino}.");
        }

        public void FinalizarViagem()
        {
            Console.WriteLine("[Trem] Trem chegando à estação final. Desembarque na plataforma.");
        }
    }
}

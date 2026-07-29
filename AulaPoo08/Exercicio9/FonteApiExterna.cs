using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio9
{
    internal class FonteApiExterna : IFonteDados
    {
        public List<string> ObterVendas()
        {
            Console.WriteLine("[Fonte: API Externa] Consumindo dados de vendas via HTTP...");
            return new List<string> { "Venda #201 - R$ 99.90", "Venda #202 - R$ 1200.00" };
        }
    }
}


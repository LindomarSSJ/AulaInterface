
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio9
{
    internal class FonteBancoDados : IFonteDados
    {
        public List<string> ObterVendas()
        {
            Console.WriteLine("[Fonte: Banco de Dados] Buscando registros de vendas...");
            return new List<string> { "Venda #101 - R$ 150.00", "Venda #102 - R$ 300.50" };
        }
    }
}

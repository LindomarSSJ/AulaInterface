
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio7
{
    internal class CarrinhoDeCompras
    {
        private readonly List<IFretavel> _itens = new List<IFretavel>();

        public void AdicionarItem(IFretavel item)
        {
            _itens.Add(item);
        }

        public decimal CalcularFreteTotal(decimal distanciaKm)
        {
            decimal freteTotal = 0m;

            foreach (var item in _itens)
            {
                freteTotal += item.CalcularFrete(distanciaKm);
            }

            return freteTotal;
        }
    }
}

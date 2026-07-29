using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio7
{
    internal class ProdutoMovel : IFretavel
    {
        public string Nome { get; set; }
        public decimal PrecoBase { get; set; }

        public ProdutoMovel(string nome, decimal precoBase)
        {
            Nome = nome;
            PrecoBase = precoBase;
        }

        public decimal CalcularFrete(decimal distanciaKm)
        {
            return (distanciaKm * 2.50m) + 20.00m;
        }
    }
}

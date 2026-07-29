using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio7
{
    internal class ProdutoLivro : IFretavel
    {
        public string Nome { get; set; }
        public decimal PrecoBase { get; set; }

        public ProdutoLivro(string nome, decimal precoBase)
        {
            Nome = nome;
            PrecoBase = precoBase;
        }

        public decimal CalcularFrete(decimal distanciaKm)
        {
            return 5.00m;
        }
    }
}

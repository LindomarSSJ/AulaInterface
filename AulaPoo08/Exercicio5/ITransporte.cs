using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio5
{
    internal interface ITransporte
    {
        void IniciarViagem(string destino);
        void FinalizarViagem();
    }
}

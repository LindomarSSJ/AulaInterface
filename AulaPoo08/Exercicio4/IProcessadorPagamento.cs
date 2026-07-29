using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio4
{
    internal interface IProcessadorPagamento
    {
        void ProcessarPagamento(decimal valor);
        void CancelarPagamento();
    }
}

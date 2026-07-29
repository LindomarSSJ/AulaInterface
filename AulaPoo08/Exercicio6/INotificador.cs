using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio6
{
    internal interface INotificador
    {
        void EnviarMensagem(string destinatario, string mensagem);
    }
}

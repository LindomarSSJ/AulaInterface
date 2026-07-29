using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio6
{
    internal class NotificadorEmail : INotificador
    {
        public void EnviarMensagem(string destinatario, string mensagem)
        {
            Console.WriteLine($"[E-mail] Enviando e-mail para '{destinatario}':");
            Console.WriteLine($"   Assunto: Confirmação de Presença");
            Console.WriteLine($"   Corpo: {mensagem}\n");
        }
    }
}

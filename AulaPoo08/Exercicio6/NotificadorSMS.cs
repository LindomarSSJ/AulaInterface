
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio6
{
    internal class NotificadorSMS : INotificador
    {
        public void EnviarMensagem(string destinatario, string mensagem)
        {
            Console.WriteLine($"[SMS] Enviando SMS para o número '{destinatario}':");
            Console.WriteLine($"   Texto: \"{mensagem}\"\n");
        }
    }
}

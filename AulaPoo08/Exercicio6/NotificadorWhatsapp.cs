using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio6
{
    internal class NotificadorWhatsapp : INotificador
    {
        public void EnviarMensagem(string destinatario, string mensagem)
        {
            Console.WriteLine($"[WhatsApp] Enviando mensagem no Zap para '{destinatario}':");
            Console.WriteLine($"   Msg: \"{mensagem}\" ✔️✔️\n");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio4
{
    internal class ProcessadorPayPal : IProcessadorPagamento
    {
        private string _emailConta;
        private string _idPagamentoPaypal;

        public ProcessadorPayPal(string emailConta)
        {
            _emailConta = emailConta;
        }

        public void ProcessarPagamento(decimal valor)
        {
            _idPagamentoPaypal = "PAY-" + Guid.NewGuid().ToString().Substring(0, 8);
            Console.WriteLine($"[PayPal] Autenticando conta '{_emailConta}'...");
            Console.WriteLine($"[PayPal] Pagamento de {valor:C2} aprovado via saldo/cartão vinculado! ID: {_idPagamentoPaypal}");
        }

        public void CancelarPagamento()
        {
            if (string.IsNullOrEmpty(_idPagamentoPaypal))
            {
                Console.WriteLine("[PayPal] Erro: Nenhum pagamento encontrado para estorno.");
                return;
            }

            Console.WriteLine($"[PayPal] Reembolsando o valor da transação {_idPagamentoPaypal} na conta do usuário...");
            _idPagamentoPaypal = null;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio4
{
    internal class ProcessadorCartaoCredito : IProcessadorPagamento
    {
        private string _numeroCartao;
        private string _transacaoId;

        public ProcessadorCartaoCredito(string numeroCartao)
        {
            _numeroCartao = numeroCartao;
        }

        public void ProcessarPagamento(decimal valor)
        {
            _transacaoId = "CC-" + Guid.NewGuid().ToString().Substring(0, 8);
            Console.WriteLine($"[Cartão de Crédito] Cobrando {valor:C2} no cartão final {_numeroCartao.Substring(_numeroCartao.Length - 4)}...");
            Console.WriteLine($"[Cartão de Crédito] Transação aprovada! ID: {_transacaoId}");
        }

        public void CancelarPagamento()
        {
            if (string.IsNullOrEmpty(_transacaoId))
            {
                Console.WriteLine("[Cartão de Crédito] Erro: Nenhum pagamento ativo para cancelar.");
                return;
            }

            Console.WriteLine($"[Cartão de Crédito] Estornando transação {_transacaoId} de volta para a fatura do cartão...");
            _transacaoId = null;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio4
{
    internal class ProcessadorBoleto : IProcessadorPagamento
    {
        private string _codigoBarras;
        public void ProcessarPagamento(decimal valor)
        {
            _codigoBarras = "34191.79001 01043.510047 91020.150008 5 900000000" + (int)valor;
            Console.WriteLine($"[Boleto Bancário] Gerando boleto no valor de {valor:C2}...");
            Console.WriteLine($"[Boleto Bancário] Linha Digitável: {_codigoBarras}");
            Console.WriteLine("[Boleto Bancário] Aguardando compensação bancária (1 a 3 dias úteis).");
        }

        public void CancelarPagamento()
        {
            if (string.IsNullOrEmpty(_codigoBarras))
            {
                Console.WriteLine("[Boleto Bancário] Erro: Nenhum boleto foi gerado para ser cancelado.");
                return;
            }

            Console.WriteLine($"[Boleto Bancário] Cancelando o registro do boleto no banco. Código: {_codigoBarras}");
            _codigoBarras = null;
        }
    }
}

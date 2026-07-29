using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio9
{
    internal class ExportadorJSON : IExportadorRelatorio
    {
        public void Exportar(List<string> dados)
        {
            Console.WriteLine("[Exportador JSON] Formatando dados em JSON...");
            foreach (var item in dados)
            {
                Console.WriteLine($"   {{\"venda\": \"{item}\"}}");
            }
            Console.WriteLine("--> Relatório JSON salvo com sucesso!\n");
        }
    }
}

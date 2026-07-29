using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio9
{
    internal class ExportadorCSV : IExportadorRelatorio
    {
        public void Exportar(List<string> dados)
        {
            Console.WriteLine("[Exportador CSV] Gerando arquivo separado por vírgulas...");
            foreach (var item in dados)
            {
                Console.WriteLine($"   📊 CSV: {item}");
            }
            Console.WriteLine("--> Relatório CSV salvo com sucesso!\n");
        }
    }
}

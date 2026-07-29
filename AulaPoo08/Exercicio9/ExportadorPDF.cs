using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio9
{
    internal class ExportadorPDF : IExportadorRelatorio
    {
        public void Exportar(List<string> dados)
        {
            Console.WriteLine("[Exportador PDF] Gerando documento PDF estilizado...");
            foreach (var item in dados)
            {
                Console.WriteLine($"   📄 PDF: {item}");
            }
            Console.WriteLine("--> Relatório PDF salvo com sucesso!\n");
        }
    }
}

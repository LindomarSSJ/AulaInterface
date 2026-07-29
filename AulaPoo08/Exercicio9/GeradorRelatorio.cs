using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio9
{
    internal class GeradorRelatorio
    {
        private readonly IFonteDados _fonteDados;
        private readonly IExportadorRelatorio _exportador;

        // Injeção de Dependência via Construtor
        public GeradorRelatorio(IFonteDados fonteDados, IExportadorRelatorio exportador)
        {
            _fonteDados = fonteDados;
            _exportador = exportador;
        }

        public void Processar()
        {
            // 1. Busca os dados de forma abstrata
            var dados = _fonteDados.ObterVendas();

            // 2. Exporta os dados no formato injetado
            _exportador.Exportar(dados);
        }
    }
}

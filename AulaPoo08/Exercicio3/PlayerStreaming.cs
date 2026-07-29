using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio3
{
    internal class PlayerStreaming : IReprodutorMultimidia
    {
        private string _urlStream = "https://streaming.com/live/12345";
        private int _tempoAtualSegundos = 0;

        public void Play()
        {
            Console.WriteLine($"[Streaming] Conectando ao buffer na URL '{_urlStream}'...");
            Console.WriteLine($"[Streaming] Reproduzindo transmissão ao vivo a partir de {_tempoAtualSegundos}s.");
        }

        public void Pause()
        {
            Console.WriteLine($"[Streaming] Transmissão pausada. Mantendo conexões em background em {_tempoAtualSegundos}s.");
        }

        public void Stop()
        {
            _tempoAtualSegundos = 0;
            Console.WriteLine("[Streaming] Conexão com o servidor encerrada.");
        }

        public void Avancar(int segundos)
        {
            _tempoAtualSegundos += segundos;
            Console.WriteLine($"[Streaming] Recarregando o buffer para avançar {segundos}s. Posição atual: {_tempoAtualSegundos}s.");
        }
    }
}

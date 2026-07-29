using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio3
{
    internal class PlayerVideo : IReprodutorMultimidia
    {
        private string _arquivoVideo = "filme_4k.mp4";
        private int _tempoAtualSegundos = 0;

        public void Play()
        {
            Console.WriteLine($"[Player Vídeo] Decodificando frames e reproduzindo '{_arquivoVideo}' em {_tempoAtualSegundos}s.");
        }

        public void Pause()
        {
            Console.WriteLine($"[Player Vídeo] Frame congelado em {_tempoAtualSegundos}s.");
        }

        public void Stop()
        {
            _tempoAtualSegundos = 0;
            Console.WriteLine("[Player Vídeo] Vídeo fechado. Tela preta.");
        }

        public void Avancar(int segundos)
        {
            _tempoAtualSegundos += segundos;
            Console.WriteLine($"[Player Vídeo] Renderizando a partir de {_tempoAtualSegundos}s (Saltou {segundos}s).");
        }
    }
}

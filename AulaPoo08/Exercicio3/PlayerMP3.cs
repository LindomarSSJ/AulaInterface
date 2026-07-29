using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio3
{
    internal class PlayerMP3 : IReprodutorMultimidia
    {
        private string _arquivoAudio = "musica_favorite.mp3";
        private int _tempoAtualSegundos = 0;

        public void Play()
        {
            Console.WriteLine($"[MP3 Player] Tocando arquivo de áudio local: '{_arquivoAudio}' no tempo {_tempoAtualSegundos}s.");
        }

        public void Pause()
        {
            Console.WriteLine($"[MP3 Player] Músicas pausadas em {_tempoAtualSegundos} segundos.");
        }

        public void Stop()
        {
            _tempoAtualSegundos = 0;
            Console.WriteLine("[MP3 Player] Reprodução parada e tempo zerado.");
        }

        public void Avancar(int segundos)
        {
            _tempoAtualSegundos += segundos;
            Console.WriteLine($"[MP3 Player] Avançado {segundos}s de áudio. Tempo atual: {_tempoAtualSegundos}s.");
        }
    }
}

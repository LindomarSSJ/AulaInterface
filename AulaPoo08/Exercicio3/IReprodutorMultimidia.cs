using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio3
{
    internal interface IReprodutorMultimidia
    {
            void Play();
            void Pause();
            void Stop();
            void Avancar(int segundos);
    }
}

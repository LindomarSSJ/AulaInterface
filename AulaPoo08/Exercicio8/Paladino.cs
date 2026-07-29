using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio8
{
    internal class Paladino : IAtacavel, ICuravel, IVoador
    {
        public void Atacar()
        {
            Console.WriteLine("[Paladino] Golpe de Espada Abençoada! Causa 20 de dano sagrado.");
        }

        public void Curar()
        {
            Console.WriteLine("[Paladino] Imposição de Mãos! Cura 15 de vida.");
        }

        public void Voar()
        {
            Console.WriteLine("[Paladino] Monta em seu Pégaso e voa graciosamente.");
        }
    }
}

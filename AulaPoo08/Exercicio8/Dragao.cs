using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio8
{
    internal class Dragao : IAtacavel, IVoador
    {
        public void Atacar()
        {
            Console.WriteLine("[Dragão] Sopro de Fogo! Causa 50 de dano em área.");
        }

        public void Voar()
        {
            Console.WriteLine("[Dragão] Abre suas grandes asas e alça voo sobre o campo de batalha.");
        }
    }
}

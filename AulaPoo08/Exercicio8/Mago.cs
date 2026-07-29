using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio8
{
    internal class Mago : IAtacavel, ICuravel
    {
        public void Atacar()
        {
            Console.WriteLine("[Mago] Lança uma Bola de Fogo! Causa 30 de dano mágico.");
        }

        public void Curar()
        {
            Console.WriteLine("[Mago] Conjura luz sagrada e regenera 25 de vida dos aliados.");
        }
    }
}

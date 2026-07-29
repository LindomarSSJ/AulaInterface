using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPoo08.Exercicio2
{
    internal class Triangulo : IFormaGeometrica
    {
        public double LadoA { get; set; }
        public double LadoB { get; set; }
        public double LadoC { get; set; }

        public Triangulo(double ladoA, double ladoB, double ladoC)
        {
            LadoA = ladoA;
            LadoB = ladoB;
            LadoC = ladoC;
        }

        public double CalcularPerimetro()
        {
            return LadoA + LadoB + LadoC;
        }

        public double CalcularArea()
        {
            double s = CalcularPerimetro() / 2.0;
            return Math.Sqrt(s * (s - LadoA) * (s - LadoB) * (s - LadoC));
        }
    }
}

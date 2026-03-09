using System;
using System.Collections.Generic;
using System.Text;

namespace Escola
{
    class Aluno : Pessoa
    {
        public String Matricula { get; set; }

        public Dictionary< string, double > Notas { get; set; }
        public Aluno()
        {
            Notas = new Dictionary< string, double >();
        }

        public double CalcularMedia()
        {
            if (Notas.Count == 0)
                return 0;

            double soma = 0;

            foreach (double nota in Notas.Values)
            {
                soma += nota;
            }

            return soma / Notas.Count;
        }
    }
}

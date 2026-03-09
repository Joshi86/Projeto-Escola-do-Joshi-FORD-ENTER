using System;
using System.Collections.Generic;
using System.Text;

namespace Escola
{
    class Professor : Pessoa
    {
        public double Salario { get; set; }
        public List<string> Materias { get; set; }

        public Professor()
        {
            Materias = new List<string>();
            Salario = 0;
        }

        public void AdicionarMateria(string materia)
        {
            if (Materias.Count < 16)
            {
                Materias.Add(materia);
                Salario += 2000;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nMatéria adicionada com sucesso!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Limite de matérias atingido.");
                Console.ResetColor();
            }
        }
    }
}

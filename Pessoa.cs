using System;
using System.Collections.Generic;
using System.Text;

namespace Escola
{
    abstract class Pessoa
    {
        public string Nome { get; set; }
        public string CPF { get; set; }
        public DateTime DataNascimento { get; set; }
    }
}

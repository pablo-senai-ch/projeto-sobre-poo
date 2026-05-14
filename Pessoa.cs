using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace cidigo_corrido
{
    public class Pessoa
    {
        public string Nome { get; set; }
        public int Idade { get; set; }

// public Pessoa (string nome , int idade);
// {
//     Nome = nome
// }

        public void Apresentar()
        {
            Console.WriteLine($"olha! meu nome é   {Nome} e tenho  {Idade}");
        }
    }
}
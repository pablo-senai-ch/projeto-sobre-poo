using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace cidigo_corrido
{
    public class Filme
    {
        public string Titulo { get; set; }
        public string  Genero { get; set; }
        public double Duracao { get; set; }

        public void ExibirInformacoes()
        {
            Console.WriteLine($"o titulo fo filme é {Titulo} o gênero do filme é {Genero} e a duracção do filme é {Duracao}" );
        }
    }
}
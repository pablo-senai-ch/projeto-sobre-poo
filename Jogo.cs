using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace cidigo_corrido
{
    public class Jogo
    {
        public string Nome { get; set; }
        public string Plataforma { get; set; }
        public int Pontuacao { get; set; }

        public void Jogar()
        {
            Console.WriteLine($"voce esta jogando o jogo {Nome} na Plataforma {Plataforma}");

        }
        public void SalvarProgresso()
        {
            Console.WriteLine($"Progresso salvo com sucesso!");
        }
        public void MostrarPontuacao()
        {
            Console.WriteLine($"sua ppntuacão foi de {Pontuacao}");
        }
    }
}
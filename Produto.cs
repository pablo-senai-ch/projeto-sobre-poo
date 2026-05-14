using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace cidigo_corrido
{
    public class Produto
    {
        public string Nome { get; set; }
        public double Preco { get; set; }
        public int Quantidade { get; set; }

        public double ValorTotal()
        {
            return Quantidade * Preco;
        }
        public void AdicionarProduto(int quantidade)
        {
            Quantidade += quantidade; 
        }
           public void RemoverProduto(int quantidade)
        {
            Quantidade -= quantidade; 
        }
    }
}
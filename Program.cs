// // Console.WriteLine("entre com as medidas do triângulo x");
// // double TrianguloA = double.Parse(Console.ReadLine());

// // double TrianguloB = double.Parse(Console.ReadLine());

// // double TrianguloC = double.Parse(Console.ReadLine());

// // Console.WriteLine("entre com as medidas do triângulo Y");
// // double TriangulYA = double.Parse(Console.ReadLine());


// // double TriangulYB = double.Parse(Console.ReadLine());

// // double TriangulYC = double.Parse(Console.ReadLine());

// // double pX =  (TrianguloA  + TrianguloB  + TrianguloC);
// // double pY =  (TriangulYA  + TriangulYB  + TriangulYC);

// // Console.WriteLine("a area do triangulo X é " + pX);
// // Console.WriteLine("a area do triangulo Y é " + pY);

// // if(pX > pY)
// // {
// //     Console.WriteLine("a maior area é o triangulo X");
// // }
// // else
// // {
// //     Console.WriteLine("a maior area é o triangulo Y");
// // }


// //////////////// CLASSE /////////////////


// using cidigo_corrido;

// Triangulo trianguloX = new Triangulo();
// Triangulo trianguloY = new Triangulo();



// Console.WriteLine("entre com os valores do triangul X");
// trianguloX.A = double.Parse(Console.ReadLine());
// trianguloX.B = double.Parse(Console.ReadLine());
// trianguloX.C = double.Parse(Console.ReadLine());

// Console.WriteLine("entre com os valores do triangul Y");

// trianguloY.A = double.Parse(Console.ReadLine());
// trianguloY.B = double.Parse(Console.ReadLine());
// trianguloY.C = double.Parse(Console.ReadLine());

// double areaX = trianguloX.Areas();
// double areaY = trianguloX.Areas();

// if(areaX > areaY)
// {
//     Console.WriteLine("o triangulo x é maior");
// }
// else
// {
//     Console.WriteLine("o triangulo Y é maior");
// }

// using System.Runtime.CompilerServices;
// using cidigo_corrido;




//  Console.WriteLine("entre com os dados do produto");
//  Console.WriteLine("Nome :");
//  Produto produto = new Produto();
// produto.Nome = Console.ReadLine();
// Console.WriteLine("prço : ");
// produto.Preco = double.Parse(Console.ReadLine());
// Console.WriteLine("quantidade : ");
// produto.Quantidade = int.Parse(Console.ReadLine());


// Console.WriteLine($"dados do produto: {produto.Nome}, quantidade {produto.Quantidade} o total é {produto.ValorTotal()}");

// Console.Write("digite o numero total de produtos para adicionar no estoque ");
// int qnt = int.Parse(Console.ReadLine());

// produto.AdicionarProduto(qnt);

// Console.WriteLine($"dados do produto: {produto.Nome}, quantidade {produto.Quantidade} o total é {produto.ValorTotal()}");

// Console.Write("digite o numero total de produtos para remover no estoque ");
//  qnt = int.Parse(Console.ReadLine());

// produto.RemoverProduto(qnt);

// using cidigo_corrido;

///////////////// Pessoa 

// Pessoa pessoa = new Pessoa();
// Console.WriteLine("entre com os dados da pessoas");

// Console.WriteLine("entre com o nome da pessoa:  ");
// pessoa.Nome = Console.ReadLine();

// Console.WriteLine("entre com a idade da pessoa : ");
// pessoa.Idade = int.Parse(Console.ReadLine());

// pessoa.Apresentar();


///////////////// Conta Corrente

// using System;
// using cidigo_corrido;

// ContaCorrente contaCorrente = new ContaCorrente();

// Console.WriteLine("Entre com o valor do depósito:");
// decimal deposito = decimal.Parse(Console.ReadLine());

// contaCorrente.Depositar(deposito);

// Console.WriteLine("Entre com o valor que gostaria de sacar:");
// decimal saque = decimal.Parse(Console.ReadLine());

// contaCorrente.Sacar(saque);

// Console.WriteLine("Operação realizada com sucesso!");


////////////// FILME /////////////
// using cidigo_corrido;

// Filme filme = new Filme();

// Console.WriteLine("Qual é o título do filme?");
// filme.Titulo = Console.ReadLine();

// Console.WriteLine("Qual é o gênero?");
// filme.Genero = Console.ReadLine();

// Console.WriteLine("Qual é a duração?");
// filme.Duracao = (Console.ReadLine());

// filme.ExibirInformacoes();


/////////////////   JOGO //////////////

using System.IO.Compression;
using cidigo_corrido;

Jogo jogo = new Jogo();

Console.WriteLine("qual jogo você esta jogando?");
jogo.Nome = Console.ReadLine();

Console.WriteLine("Em qual plataforma você esta jogando nesse momento?");
jogo.Plataforma = Console.ReadLine();

Console.WriteLine("Qual pontuação voce obteve ate agora?");
jogo.Pontuacao = int.Parse(Console.ReadLine());


Console.WriteLine($"o nome do jogo é {jogo.Nome}, voce esta jogando na plataforma {jogo.Plataforma} e obteve uma pontuação de {jogo.Pontuacao}");

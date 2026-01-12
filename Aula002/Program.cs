
using Aula002.Models;

namespace Aula002
{
    public class Program
    {
        static void Main(string[] args)
        {

            bool ligado = true;
            Produto p = new Produto();


            while (ligado)
            {
                Console.WriteLine("Digite o que quer fazer: ");
                Console.WriteLine("1 - Adicionar produto");
                Console.WriteLine("2 - Listar produto");
                Console.WriteLine("3 - Atualizar produto");
                Console.WriteLine("4 - Deletar produto");
                Console.WriteLine("5 - Sair");

                int opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("Digite o nome do produto: ");
                        string nomeP = Console.ReadLine();
                        Console.WriteLine("Digite a quantidade do produto: ");
                        int qntP = int.Parse(Console.ReadLine());
                        Console.WriteLine("Digite o preço do produto: ");
                        decimal precoP = decimal.Parse(Console.ReadLine());

                        p.CriarProduto(nomeP, qntP, precoP);
                        break;

                    case 2:
                        p.ListarProduto();
                        break;

                    case 3:
                        Console.WriteLine("Qual produto quer atualizar?");
                        string resposta = Console.ReadLine();

                        p.AtualizarProduto(resposta);
                        break;

                    case 4:
                        Console.WriteLine("Qual produto quer deletar?");
                        string resposta2 = Console.ReadLine();

                        p.DeletarProduto(resposta2);
                        break;
                    case 5:
                        ligado = false;
                        break;

                 
                }

            }
            
        }
    }
}
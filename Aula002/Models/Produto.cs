
namespace Aula002.Models
{
    public class Produto
    {
        public Guid Id { get; private set; }
        public string Nome { get; set; }
        public int Quantidade { get; set; }
        public decimal Preco { get; set; }

        public Produto()
        {
        }

        public Produto(string nome, int quantidade, decimal preco)
        {
            Id = Guid.NewGuid();
            Nome = nome;
            Quantidade = quantidade;
            Preco = preco;
        }

        List<Produto> produtos = new List<Produto>();

        public void CriarProduto(string nomeP, int quantidadeP, decimal precoP)
        {
            produtos.Add(new Produto(nomeP, quantidadeP, precoP));
        }

        public void ListarProduto()
        {
            foreach (Produto produto in produtos)
            {
                Console.WriteLine($"{produto.Id}, {produto.Nome}, {produto.Quantidade}, {produto.Preco}");
            }
        }

        public void AtualizarProduto(string nome)
        {
            var produto = produtos.FirstOrDefault(p => p.Nome == nome);
            if (produto != null)
            {
              
                Console.Write("Nova quantidade: ");
                if (int.TryParse(Console.ReadLine(), out int novaQuantidade))
                {
                    produto.Quantidade = novaQuantidade;
                }
                Console.Write("Novo preço: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal novoPreco))
                {
                    produto.Preco = novoPreco;
                }
            }
            else
            {
                Console.WriteLine("Produto não encontrado.");
            }


        }

        public void DeletarProduto(string nome)
        {
            var produto = produtos.FirstOrDefault(p => p.Nome == nome);
            if (produto != null)
            {
                produtos.Remove(produto);
            }
            else
            {
                Console.WriteLine("Produto não encontrado.");
            }

        }

    }
}

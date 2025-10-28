class EstoqueDeProdutos 
{
    string NomeDoProduto;
    int QuantidadeEmEstoque;


    // Funcionalidades de adicionar novos produtos, e exibir produtos em estoque

    public void AdicionarProduto(string nome, int quantidade) 
    {
        NomeDoProduto = nome;
        QuantidadeEmEstoque += quantidade;
    }

    public void ExibirProduto() 
    {
        System.Console.WriteLine($"Produto: {NomeDoProduto}, Quantidade em estoque: {QuantidadeEmEstoque}");
    }
}
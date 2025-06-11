using Aula_Constructor;

// Produto produto = new Produto();
// Console.WriteLine("Entre com os dados do produto");
// produto.Nome = Console.ReadLine();
// produto.Valor = double.Parse(Console.ReadLine());
// produto.Quantidade = int.Parse(Console.ReadLine());
// Console.WriteLine(produto.Exibir());

Produto p = new Produto("Tv", 1000, 10);
p.Valor = 50;

Console.WriteLine(p.Exibir());
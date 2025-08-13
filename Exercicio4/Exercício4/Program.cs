namespace Exercício4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Compra na cantina");

            int quantidadeSalgadinho = 2;
            double precoSalgadinho = 3.50;
            double totalSalgadinho = precoSalgadinho * quantidadeSalgadinho;
            int quantidadeRefrigerante = 2;
            double precoRefrigerante = 4.50;
            double totalRefrigerante = precoRefrigerante * quantidadeRefrigerante;

            double totalCompra = totalRefrigerante + totalSalgadinho;

            Console.WriteLine($"Custo Salgadinho: R${totalSalgadinho}");
            Console.WriteLine($"Custo Refrigerante: R${totalRefrigerante}");
            Console.WriteLine($"Total da Compra: R${totalCompra}");
        }
    }
}

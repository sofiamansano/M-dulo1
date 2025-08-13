namespace Exercicio11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- O Carrinho de Compras ---");

            double totalCompra = 0.0;
            char continuarComprando = 's';


            while (continuarComprando == 's')
            {
                Console.WriteLine("Digite o Preço de um item: ");
                double valorItem = Convert.ToDouble(Console.ReadLine());
                totalCompra = valorItem + totalCompra;

                Console.WriteLine("Deseja continuar adicionando itens? ('s' para sim e 'n' para não): ");
                continuarComprando = Convert.ToChar(Console.ReadLine());
            }
            Console.WriteLine($"Total da sua compra: {totalCompra}");

        }
    }
}
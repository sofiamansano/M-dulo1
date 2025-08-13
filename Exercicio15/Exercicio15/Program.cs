namespace Exercicio15
{
    internal class Program
    {

        static bool VerificarPrecoPromocional(double precoProduto, double precoMaximoPromocao)
        {
            return precoProduto <= precoMaximoPromocao;
        }

        static void Main(string[] args)
        {
            double precoMaximo = 50.0;


            double preco1 = 45.0;
            Console.WriteLine($"Verificando produto 1 (R$ {preco1:F2} com máximo R$ {precoMaximo:F2}):");
            if (VerificarPrecoPromocional(preco1, precoMaximo))
            {
                Console.WriteLine("Está em promoção!\n");
            }
            else
            {
                Console.WriteLine("Não está em promoção.\n");
            }


            double preco2 = 55.0;
            Console.WriteLine($"Verificando produto 2 (R$ {preco2:F2} com máximo R$ {precoMaximo:F2}):");
            if (VerificarPrecoPromocional(preco2, precoMaximo))
            {
                Console.WriteLine("Está em promoção!\n");
            }
            else
            {
                Console.WriteLine("Não está em promoção.\n");
            }
        }
    }

}
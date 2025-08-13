namespace Exercicio14
{
    internal class Program
    {
        static double CalcularMedia(double nota1, double nota2, double nota3)
        {
            double media = (nota1 + nota2 + nota3) / 3;
            return media;
        }

        static void Main(string[] args)
        {

            double mediaFinal = CalcularMedia(7.5, 8.0, 6.0);


            Console.WriteLine($"A média é: {mediaFinal:F2}");
        }
    }
}

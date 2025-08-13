namespace Exercicio6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Média escolar e aprovação");

            double nota1 = 7.5;
            double nota2 = 8.0;
            double nota3 = 6.5;
            double media = (nota1 + nota2 + nota3) / 3;

            Console.WriteLine($"Nota 1: {nota1}");
            Console.WriteLine($"Nota 2: {nota2:F1}");
            Console.WriteLine($"Nota 3: {nota3}");

            int frequencia = 75;

            Console.WriteLine($"Frequência: {frequencia}%");
            Console.WriteLine();

            Console.WriteLine($"Média do Aluno: {media:F1}");
            Console.WriteLine($"Aluno aprovado? {media >= 7.0 && frequencia >= 75}");
        }
    }
}

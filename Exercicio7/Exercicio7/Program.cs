namespace Exercicio7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Verificador de senha simples");

            string senhaCorreta = "aulaCsharp";
            string senhaDigitada = "aulaCsharp";

            Console.WriteLine($"Senha digitada: {senhaDigitada}");

            if (senhaDigitada == senhaCorreta)
            {
                Console.WriteLine("Senha correta! Acesso liberado.");
            }
            else
            {
                Console.WriteLine("Senha incorreta! Acesso negado");
            }
        }
    }
}

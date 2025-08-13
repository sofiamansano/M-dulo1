namespace Exercicio12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Login Simples ---");

            string usuarioCorreto = "aluno";
            string senhaCorreta = "1234";
            string usuarioDigitado = "";
            string senhaDigitada = "";

            Console.WriteLine("--- Login ---");

            do
            {
                Console.WriteLine("Digite o nome de usuario:");
                usuarioDigitado = Convert.ToString(Console.ReadLine());

                Console.Write("Digite a senha: ");
                senhaDigitada = Convert.ToString(Console.ReadLine());

                if (usuarioDigitado != usuarioCorreto || senhaDigitada != senhaCorreta)
                {
                    Console.WriteLine("Usuário ou senha inválidos! Tente novamente.");
                }
            }
            while (usuarioDigitado != usuarioCorreto || senhaDigitada != senhaCorreta);

            Console.WriteLine($"Login efetuado com sucesso! Seja Bem-vindo, {usuarioDigitado}.");
        }
    }
}
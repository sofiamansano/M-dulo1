namespace Exercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("O desafio da idade");

            int idadeParticipante = 17;
            bool temAutorizacao = true;
            bool jaJogouAntes = false;

            bool maiorOuIgual16 = idadeParticipante >= 16;
            bool exatamente17 = idadeParticipante == 17;

            Console.WriteLine($"Idade: {idadeParticipante}");
            Console.WriteLine($"Tem autorização dos pais? {temAutorizacao}");
            Console.WriteLine($"Já jogou antes? {jaJogouAntes}");
            Console.WriteLine();

            Console.WriteLine($"Maior ou igual a 16 anos? {maiorOuIgual16}");
            Console.WriteLine($"Exatamente 17 anos? {exatamente17}");
            Console.WriteLine();

            Console.WriteLine($"Pode jogar 1 (idade >= 16 E autorização)? {idadeParticipante >= 16 && temAutorizacao}");
            Console.WriteLine($"Pode jogar 2 (idade >= 16 OU já jogou)? {idadeParticipante >= 16 || jaJogouAntes}");
            Console.WriteLine($"Não pode jogar (NÃO tem autorização)? {!temAutorizacao}");
        }
    }
}

namespace Exercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-- Cartão de Visitas Digital --");
            Console.WriteLine();

            string nomeProfissional = "João Programador";
            string emailContato = "joao.prog@exemplo.com";
            int idade = DateTime.Now.Year - 2007;
            bool estaDisponivel = true;

            Console.WriteLine($"Nome: {nomeProfissional}");
            Console.WriteLine($"Email: {emailContato}");
            Console.WriteLine($"Idade: {idade} anos");
            Console.WriteLine("Status: " + (estaDisponivel ? "Disponível para projetos!" : "Não está disponível no momento!"));

            estaDisponivel = false;
            Console.WriteLine();
            Console.WriteLine("-- Status Atualizado --");
            Console.WriteLine();

            Console.WriteLine($"Nome: {nomeProfissional}");
            Console.WriteLine($"Email: {emailContato}");
            Console.WriteLine($"Idade: {idade} anos");
            Console.WriteLine("Status: " + (estaDisponivel ? "Disponível para projetos!" : "Não está disponível no momento!"));
        }
    }
}

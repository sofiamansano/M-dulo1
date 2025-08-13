namespace Exercício1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Minha caixa de informações");
            Console.WriteLine();

            string meuNome = "Sofia da Costa Mansano";
            Console.WriteLine($"Meu nome: {meuNome}");


            int minhaIdade = 16;
            Console.WriteLine($"Minha Idade: {minhaIdade} anos");


            double meuPeso = 59;
            Console.WriteLine($"Meu peso: {meuPeso}kg");

            bool temAnimalEstimação = true;
            bool naoTemAnimalEstimaçao = false;
            Console.WriteLine($"Tem animal de estimação? {temAnimalEstimação}");
        }
    }
}

namespace Exercicio9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Escolha do transporte");

            int tipoTrajeto = 1;

            Console.WriteLine("Escolha seu tipo de trajeto:");
            Console.WriteLine("1: Trajeto Curto");
            Console.WriteLine("2: Trajeto Médio");
            Console.WriteLine("3: Trajeto Longo");
            Console.WriteLine("Qualquer outro número: Trajeto inválido");
            Console.WriteLine();
            Console.WriteLine($"Tipo de trajeto escolhido: {tipoTrajeto}");

            switch (tipoTrajeto)
            {
                case 1:
                    Console.WriteLine("Sugestão: Vá a pé ou de bicicleta");
                    break;
                case 2:
                    Console.WriteLine("Sugestão: Use transporte público ou carro.");
                    break;
                case 3:
                    Console.WriteLine("Sugestão: Considere avião ou ônibus de viagem.");
                    break;
                default:
                    Console.WriteLine("Tipo de trajeto inválido. Por favor escolha 1, 2 ou 3");
                    break;
            }
        }
    }
}

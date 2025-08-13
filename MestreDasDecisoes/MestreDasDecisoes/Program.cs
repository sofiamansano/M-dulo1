namespace MestreDasDecisoes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("O mestre das decisões em ação!");
            Console.WriteLine();

            Console.WriteLine("Decisões simples utilizando IF/ELSE");

            bool estaChovendo = true;
            bool fazSol = false;

            Console.WriteLine("Está chovendo? " + estaChovendo);
            Console.WriteLine($"Faz sol? {fazSol}");

            if (estaChovendo)
            {
                Console.WriteLine("Leve o guarda-chuva!");
            }
            else if (fazSol)
            {
                Console.WriteLine("Use óculos e um boné.");
            }
            else
            {
                Console.WriteLine("Vista-se normalmente.");
            }

            Console.WriteLine();
            Console.WriteLine("Decisão com idade para entrar no clube");

            int idade = 17;
            bool temConvite = true;

            Console.WriteLine($"Idade: {idade}");
            Console.WriteLine($"Tem convite? {temConvite}");

            // verificar se idade é maior ou igual a 18 E se tem convite
            if (idade >= 18 && temConvite)
            {
                Console.WriteLine("Você pode entrar no clube!");
            }
            // verificar se tem convite mas idade é menor que 18
            else if (idade < 18 && temConvite)
            {
                Console.WriteLine("Você pode entrar no clube, mas não tem responsável para ingressar.");
            }
            // se nao tem idade nem convite
            else
            {
                Console.WriteLine("Você não pode entrar no clube.");
            }

            Console.WriteLine();
            Console.WriteLine("Decisões utilizando SWITCH (escolha)");

            Console.WriteLine("Avaliação de notas (A, B, C, D, E e F)");

            char nota = 'A';
            //char sempre com aspas simpes '';

            Console.WriteLine($"Nota: {nota}");

            switch (nota)
            {
                case 'A':
                    Console.WriteLine("Parabéns, excelente desempenho!");
                    break;
                case 'B':
                    Console.WriteLine("Muito bom, continue assim!");
                    break;
                case 'C':
                    Console.WriteLine("Bom, mas pode melhorar.");
                    break;
                case 'D':
                    Console.WriteLine("Regular.");
                    break;
                case 'E':
                    Console.WriteLine("Insuficiente.");
                    break;
                case 'F':
                    Console.WriteLine("Reporvado, refaça a prova");
                    break;
                default:
                    Console.WriteLine("Nota inválida, pode favor verifique.");
                    break;
            }
        }
    }
}
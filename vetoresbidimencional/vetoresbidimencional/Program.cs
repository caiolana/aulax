using System;

namespace vetoresbidimencional
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[,] agenda;
            int i;

            agenda = new string[3,3];

            Console.WriteLine("== cadastro ==");
            for (i = 0; i < 2; i++)

            {
                Console.WriteLine($" nome da {i + 1}ª pessoa ");
                agenda[i, 0] = Console.ReadLine();
                Console.WriteLine($" cpf da {i + 1}ª pessoa ");
                agenda[i, 1] = Console.ReadLine();
                Console.WriteLine($" bairo da {i + 1}ª pessoa ");
                agenda[i, 2] = Console.ReadLine();    
            }

            for (i = 0; i < 3; i++) ;
            {
                Console.WriteLine($"\n pessoa {i + 1}: ");
                Console.WriteLine($"nome: {agenda[i, 0]}");
                Console.WriteLine($"cpf: {agenda[i, 1]}");
                Console.WriteLine($"bairro: {agenda[i, 2]}");
            }

        }
     
    }
}

// Projeto de Avaliação (Revisado) - Variante 4: Mini Calculadora com menu
// O código abaixo deve exibir um menu de operações e executar a escolhida, repetindo até que o usuário deseje sair.

using System;

class Program
{
    static void Main()
    {
        bool encerrar = false;

        while (!encerrar)
        { //added {
            Console.WriteLine("1 Somar");
            Console.WriteLine("2 Subtrair");
            Console.WriteLine("3 Multiplicar");
            Console.WriteLine("4 Dividir");
            Console.WriteLine("0 Sair");
            Console.Write("Escolha: ");
            int opcao = Convert.ToInt32(Console.ReadLine());


            if (opcao == 0)
            { //added {}
                encerrar = true;
                continue; // added continue to skip the rest of the loop
            }

            Console.WriteLine("Digite o primeiro número: ");
            float x = float.Parse(Console.ReadLine());
            Console.WriteLine("Digite o segundo número: ");
            float y = float.Parse(Console.ReadLine());
            

            switch (opcao)
            {
                case 1:

                    Console.WriteLine("Resultado: " + (x + y));  // swapped - for +
                    break; // added 'break'
                case 2:

                    Console.WriteLine("Resultado: " + (x - y)); // swapped + for -
                    break; //added 'break' 
                case 3:

                    Console.WriteLine("Resultado: " + (x * y)); // swapped / for *
                    break; //added 'break' 
                case 4:

                    if (y == 0)
                    { //added {}
                        Console.WriteLine("Divisão por zero");
                        break;
                    }
                    else
                    { //added {}
                        Console.WriteLine("Resultado: " + (x / y)); //swapped * for /
                    }
                    break; //added 'break' 
                default:
                    Console.WriteLine("Opção inválida");
                    break; //added 'break'
            }
        }
    }
}
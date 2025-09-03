using System;

// A classe principal do nosso programa
class Program
{
    // O método Main é o ponto de entrada, onde tudo começa
    static void Main(string[] args)
    {
        // Mostra o menu de opções para o usuário
        Console.WriteLine("--- Minha Calculadora ---");
        Console.WriteLine("Escolha uma das operações abaixo:");
        Console.WriteLine("SOMA");
        Console.WriteLine("SUBTRACAO"); // Alterado para não ter acento, facilitando a digitação
        Console.WriteLine("MULTIPLICACAO"); // Alterado para não ter acento
        Console.WriteLine("DIVISAO"); // Alterado para não ter acento
        Console.WriteLine("RAIZ QUADRADA");
        Console.WriteLine("-------------------------");

        // Pede para o usuário digitar e fica esperando
        Console.Write("Digite a sua escolha: ");

        // Lê o que o usuário digitou e guarda na variável
        string operacaoEscolhida = Console.ReadLine("");

        // --- LÓGICA PRINCIPAL COM IF / ELSE IF ---

        if (operacaoEscolhida == "SOMA")
        {
            Console.Write("Digite o primeiro número: ");
            double primeiroNumero = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o segundo número: ");
            double segundoNumero = Convert.ToDouble(Console.ReadLine());

            double resultado = primeiroNumero + segundoNumero;
            Console.WriteLine("O resultado da soma é: " + resultado);
        }
        else if (operacaoEscolhida == "SUBTRACAO")
        {
            Console.Write("Digite o primeiro número: ");
            double primeiroNumero = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o segundo número: ");
            double segundoNumero = Convert.ToDouble(Console.ReadLine());

            double resultado = primeiroNumero - segundoNumero;
            Console.WriteLine("O resultado da subtração é: " + resultado);
        }
        else if (operacaoEscolhida == "MULTIPLICACAO")
        {
            Console.Write("Digite o primeiro número: ");
            double primeiroNumero = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o segundo número: ");
            double segundoNumero = Convert.ToDouble(Console.ReadLine());

            double resultado = primeiroNumero * segundoNumero;
            Console.WriteLine("O resultado da multiplicação é: " + resultado);
        }
        else if (operacaoEscolhida == "DIVISAO")
        {
            Console.Write("Digite o primeiro número (dividendo): ");
            double primeiroNumero = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o segundo número (divisor): ");
            double segundoNumero = Convert.ToDouble(Console.ReadLine());

            // Verificação importante: Não podemos dividir por zero!
            if (segundoNumero != 0)
            {
                double resultado = primeiroNumero / segundoNumero;
                Console.WriteLine("O resultado da divisão é: " + resultado);
            }
            else
            {
                Console.WriteLine("Erro: Não é possível dividir por zero!");
            }
        }
        else if (operacaoEscolhida == "RAIZ QUADRADA")
        {
            Console.Write("Digite o número para calcular a raiz quadrada: ");
            double numero = Convert.ToDouble(Console.ReadLine());

            // A raiz quadrada é uma função da biblioteca de matemática do C#
            double resultado = Math.Sqrt(numero);
            Console.WriteLine("A raiz quadrada de " + numero + " é: " + resultado);
        }
        else
        {
            // Se o usuário não digitou nenhuma das opções válidas
            Console.WriteLine("Operação inválida! Por favor, escolha uma da lista.");
        }

        Console.WriteLine("\nPressione qualquer tecla para fechar.");
        Console.ReadKey(); // Pausa o programa antes de fechar a janela
    }
}
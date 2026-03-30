using System;
using System.Globalization;

namespace SistemaBancarioInterativo
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = new CultureInfo("pt-BR");
            decimal saldoDisponivel = 2500.50m; 
            bool continuar = true;

            Console.WriteLine("=== BEM-VINDO AO BYTEBANK ===");

            while (continuar)
            {
                Console.WriteLine("\n----------------------------------");
                Console.WriteLine($"Saldo disponível: R$ {saldoDisponivel:N2}");
                Console.Write("Digite o valor para sacar (ou '0' para sair): R$ ");
                
                string entrada = Console.ReadLine();

                if (entrada.ToLower() == "sair" || entrada == "0")
                {
                    continuar = false;
                    continue;
                }

                if (decimal.TryParse(entrada, out decimal valorSaque))
                {
                    try 
                    {
                        saldoDisponivel = ExecutarOperacaoSaque(saldoDisponivel, valorSaque);
                        
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"[SUCESSO] Saque de R$ {valorSaque:N2} realizado!");
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"[BLOQUEADO] {ex.Message}");
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("[ERRO] Entrada inválida. Use apenas números.");
                }

                Console.ResetColor();
            }

            Console.WriteLine("\nSessão encerrada. Obrigado por utilizar o ByteBank!");
            Console.ReadKey();
        }

        public static decimal ExecutarOperacaoSaque(decimal saldo, decimal valor)
        {
            if (valor <= 0)
                throw new InvalidOperationException("O valor do saque deve ser positivo.");

            if (valor > saldo)
                throw new InvalidOperationException("Saldo insuficiente. Operação negada.");

            return saldo - valor;
        }
    }
}
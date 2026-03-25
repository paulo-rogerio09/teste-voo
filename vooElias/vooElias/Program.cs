using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vooElias
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Criando um voo com 100 poltronas
            Voo meuVoo = new Voo(2045, DateTime.Now, 100);

            Console.WriteLine("Voo Número: " + meuVoo.GetVoo());
            Console.WriteLine("Data e Hora: " + meuVoo.GetData());
            Console.WriteLine("Total de Vagas: " + meuVoo.Vagas());

            int poltronaEscolhida = -1;

            // O programa vai rodar até o usuário digitar 0
            while (poltronaEscolhida != 0)
            {
                try
                {
                    Console.Write("\nDigite o número da poltrona que deseja (1 a 100) ou 0 para sair: ");
                    poltronaEscolhida = int.Parse(Console.ReadLine());

                    if (poltronaEscolhida == 0)
                    {
                        Console.WriteLine("Encerrando o sistema de reservas");
                    }
                    else if (poltronaEscolhida > 0 && poltronaEscolhida <= 100)
                    {
                        // O método Ocupa retorna true se conseguiu reservar, e false se já estava ocupada
                        bool conseguiuReservar = meuVoo.Ocupa(poltronaEscolhida);

                        if (conseguiuReservar == true)
                        {
                            Console.WriteLine($"Poltrona {poltronaEscolhida} reservada para você.");
                        }
                        else
                        {
                            Console.WriteLine($"A poltrona {poltronaEscolhida} já está ocupada. Por favor, escolha outra.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("-> ERRO: Número de poltrona inválido! Escolha entre 1 e 100.");
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("VOCÊ COMETEU UM ERRO");
                    poltronaEscolhida = -1; 
                    break;
                }
               
            }

            Console.WriteLine("\nResumo final do voo:");
            Console.WriteLine("Vagas restantes: " + meuVoo.Vagas());
            Console.WriteLine("Próxima poltrona totalmente livre: " + meuVoo.ProximoLivre());

            Console.WriteLine("\nPressione qualquer tecla para fechar...");
            Console.ReadKey();
        }
    }
}

using System;
using System.Collections.Generic;

namespace PizzariaConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Pizza> cardapio = new List<Pizza>()
            {
                new PizzaSalgada("Calabresa", 40.00, "Molho, calabresa e muçarela", temBordaRecheada: false),
                new PizzaSalgada("Quatro Queijos Premium", 45.00, "Muçarela, catupiry, provolone e parmesão", temBordaRecheada: true),
                new PizzaDoce("Chocolate com Morango", 48.00, "Chocolate ao leite e morangos frescos", "Raspas de chocolate branco"),
                new PizzaDoce("Prestígio", 46.00, "Chocolate e coco ralado", "Leite condensado")
            };

            Pedido pedidoAtual = new Pedido();
            bool executando = true;

            while (executando)
            {
                Console.Clear();
                Console.WriteLine("=======================================");
                Console.WriteLine("   PIZZARIA   ");
                Console.WriteLine("=======================================");
                Console.WriteLine("1. Ver Cardápio");
                Console.WriteLine("2. Adicionar Pizza ao Pedido");
                Console.WriteLine("3. Ver Pedido");
                Console.WriteLine("4. Finalizar Pedido");
                Console.WriteLine("0. Sair");
                Console.WriteLine("=======================================");
                Console.Write("Escolha uma opção: ");

                string? opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("=== CARDÁPIO DA CASA ===\n");
                        for (int i = 0; i < cardapio.Count; i++)
                        {
                            Console.Write($"[{i + 1}] ");
                            cardapio[i].ExibirDados();
                            Console.WriteLine();
                        }
                        Console.WriteLine("Pressione qualquer tecla para voltar...");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Clear();
                        Console.WriteLine("=== ADICIONAR AO PEDIDO ===\n");
                        for (int i = 0; i < cardapio.Count; i++)
                        {
                            Console.WriteLine($"[{i + 1}] {cardapio[i].Nome} - R$ {cardapio[i].Preco:F2}");
                        }
                        Console.Write("\nEscolha o número da pizza: ");

                        if (int.TryParse(Console.ReadLine(), out int escolha) && escolha >= 1 && escolha <= cardapio.Count)
                        {
                            pedidoAtual.AdicionarPizza(cardapio[escolha - 1]);
                        }
                        else
                        {
                            Console.WriteLine("\nOpção inválida!");
                        }

                        Console.WriteLine("\nPressione qualquer tecla para voltar...");
                        Console.ReadKey();
                        break;

                    case "3":
                        Console.Clear();
                        pedidoAtual.ExibirResumo();
                        Console.WriteLine("\nPressione qualquer tecla para voltar...");
                        Console.ReadKey();
                        break;

                    case "4":
                        Console.Clear();
                        if (pedidoAtual.Itens.Count == 0)
                        {
                            Console.WriteLine("Seu carrinho está vazio!");
                        }
                        else
                        {
                            pedidoAtual.ExibirResumo();
                            Console.WriteLine("\nPedido enviado para o forno!");
                            pedidoAtual.LimparPedido();
                        }
                        Console.WriteLine("\nPressione qualquer tecla para voltar...");
                        Console.ReadKey();
                        break;

                    case "0":
                        Console.WriteLine("\nAté a próxima!");
                        executando = false;
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida!");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}

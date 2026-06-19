using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzariaConsole
{
    internal class Pedido
    {
        public List<Pizza> Itens { get; private set; } = new List<Pizza>();

        public void AdicionarPizza(Pizza pizza)
        {
            Itens.Add(pizza);
            Console.WriteLine($"\n[+] {pizza.Nome} adicionada ao seu pedido!");
        }

        public double CalcularTotal()
        {
            double total = 0;
            foreach (var pizza in Itens)
            {
                total += pizza.Preco;
            }
            return total;
        }

        public void ExibirResumo()
        {
            if (Itens.Count == 0)
            {
                Console.WriteLine("\nSeu carrinho está vazio.");
                return;
            }

            Console.WriteLine("\n====== RESUMO DO PEDIDO ======");
            foreach (var pizza in Itens)
            {
                Console.WriteLine($"- {pizza.Nome}: R$ {pizza.Preco:F2}");
            }
            Console.WriteLine("------------------------------");
            Console.WriteLine($"Total Atual: R$ {CalcularTotal():F2}");
            Console.WriteLine("==============================");
        }

        public void LimparPedido()
        {
            Itens.Clear();
        }
    }
    
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzariaConsole
{
    internal class Pizza
    {
            public string Nome { get; set; }
            public double Preco { get; set; }
            public string Ingredientes { get; set; }

            public Pizza(string nome, double preco, string ingredientes)
            {
                Nome = nome;
                Preco = preco;
                Ingredientes = ingredientes;
            }
            public virtual void ExibirDados()
            {
                Console.WriteLine($"{Nome} - R$ {Preco:F2}");
                Console.WriteLine($"   Ingredientes: {Ingredientes}");
            }
        }
    }


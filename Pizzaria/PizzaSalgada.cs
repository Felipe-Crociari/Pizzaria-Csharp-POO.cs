using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzariaConsole
{
    internal class PizzaSalgada : Pizza
    {
            public bool TemBordaRecheada { get; set; }

            public PizzaSalgada(string nome, double preco, string ingredientes, bool temBordaRecheada)
                : base(nome, temBordaRecheada ? preco + 5.00 : preco, ingredientes)
            {
                TemBordaRecheada = temBordaRecheada;
            }

            public override void ExibirDados()
            {
                base.ExibirDados();
                Console.WriteLine($"   Borda Recheada: {(TemBordaRecheada ? "Sim (+R$ 5,00 incluso)" : "Não")}");
            }
        }
    }


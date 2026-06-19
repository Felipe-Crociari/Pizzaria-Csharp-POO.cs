using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzariaConsole
{
    internal class PizzaDoce : Pizza
    {
        public string CoberturaAdicional { get; set; }

    public PizzaDoce(string nome, double preco, string ingredientes, string coberturaAdicional)
        : base(nome, preco, ingredientes)
    {
        CoberturaAdicional = coberturaAdicional;
    }

    public override void ExibirDados()
    {
        base.ExibirDados(); 
        Console.WriteLine($"   Cobertura Extra: {CoberturaAdicional}");
    }

    }
    
}
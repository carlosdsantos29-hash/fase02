using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace carlos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Banco banco = new Banco();
            
            Transacao minhaTransacao = new Transacao();
            minhaTransacao.Valor = 250.00m;
            minhaTransacao.Data = DateTime.Now;
            minhaTransacao.Tipo = "PIX";

            Console.WriteLine("REGISTRO BACENTRO");
            Console.WriteLine($"COd Banco: ");
            banco.CodBacen = Console.ReadLine();

            Console.WriteLine($"Codigo: {banco.CodBacen}");
            Console.WriteLine("----------------------");
            Console.WriteLine($"Tipo: {minhaTransacao.Tipo} ");
            Console.WriteLine($"Valor: {minhaTransacao.Valor}");
            Console.WriteLine($"Data: ");

        }
    }
}

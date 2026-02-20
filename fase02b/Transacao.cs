using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carlos
{
    internal class Transacao
    {
        private decimal _valor;

        public decimal Valor
        {
            get { return _valor; }
            set
            {
                if (value > 0)
                {
                    _valor = value;
                }
                else
                {
                    Console.WriteLine("Erro: O valor deve ser maior que zero.");
                }
            }
        }
        public string Tipo { get; set; }
        public DateTime Data { get; set; }
        public ContaBancaria ContaOrigem { get; set; }
        public ContaBancaria ContaDestino { get; set; }
    }
}

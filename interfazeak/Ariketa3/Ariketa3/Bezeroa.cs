using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ariketa3
{
    internal class Bezeroa : Kontaktua
    {
        public string Kategoria { get; set; }

        public Bezeroa(string nan, string izena, string abizena, string emaila, string kategoria)
           : base(nan, izena, abizena, emaila)
        {
            Kategoria = kategoria;
        }
        public override void Gorde()
        {
            Console.WriteLine("Bezeroa ondo gorde da");
        }
        public override string ToString()
        {
            return base.ToString() + $" - Kategoria: {Kategoria}";
        }
    }
}

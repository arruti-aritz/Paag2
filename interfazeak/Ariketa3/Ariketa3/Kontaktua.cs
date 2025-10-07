using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ariketa3
{
    internal class Kontaktua
    {
      
        public string Nan { get; set; }
        public string Izena { get; set; }
        public string Abizena { get; set; }

        public virtual string Emaila { get; set; }

        public string izenOsoa
        {
            get { return $"{Izena} {Abizena}"; }
        }

        public virtual void Gorde()
        {
            Console.WriteLine("Kontaktua ondo gorde da");
        }

        public Kontaktua(string nan, string izena, string abizena, string emaila)
        {
            Nan = nan;
            Izena = izena;
            Abizena = abizena;
            Emaila = emaila;
        }

        public override string ToString()
        {
            return $"{Nan} - {izenOsoa} ({Emaila})";
        }
    }
}


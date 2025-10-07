using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ariketa3
{
    internal class Langile : Kontaktua
    {
        public double Soldata { get; set; }
        public string SegurtasunSoziala { get; set; }

        private string emaila;
        public override string Emaila
        {
            get { return emaila; }
            set
            {
                try { 

                    if (value.Length < 14 || value.Substring(value.Length - 14, 14) != "@iesunibhi.com")
                    {
                        Exception ex = new Exception("Emaila ez duzu ondo jarri");
                        throw ex;
                    }

                    emaila = value;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Errorea: " + ex.Message);
                }
            }
        }

        public Langile(string nan, string izena, string abizena, string emaila, double soldata, string segurtasunSoziala)
            : base(nan, izena, abizena, emaila)
        {
            Soldata = soldata;
            SegurtasunSoziala = segurtasunSoziala;
        }

        public override void Gorde()
        {
            Console.WriteLine("Langilea ondo gorde da");
        }

        public override string ToString()
        {
            return $"{base.ToString()} - Soldata: {Soldata}€ - SS: {SegurtasunSoziala}";
        }
    }
}

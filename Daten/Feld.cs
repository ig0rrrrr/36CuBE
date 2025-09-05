using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace _36CuBE.Daten
{
    internal class Feld
    {
        public Groesse groesse; // Eins, Zwei, Drei, Vier, Fuenf, Sechs
        public Farbe? farbe; // Rot, Orange, Gelb, Grün, Blau, Lila

        public Feld(Groesse groesse)
        {
            this.groesse = groesse;
        }

        public override string ToString()
        {
            return "{ " + Helper.GroesseText(this.groesse) + " " + Helper.FarbeText(this.farbe) + " }";
        }
    }
}

using _36CuBE.Daten;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace _36CuBE
{
    internal static class Helper
    {
        public static string FarbeText(Farbe? farbe)
        {
            switch (farbe)
            {
                case Farbe.Rot: return "R";
                case Farbe.Orange: return "O"; 
                case Farbe.Gelb: return "G";
                case Farbe.Gruen: return "U"; 
                case Farbe.Blau: return "B";
                case Farbe.Lila: return "L"; 
            }

            return " ";
        }

        public static string GroesseText(Groesse groesse)
        {
            return Helper.GroesseNummer(groesse).ToString();
        }

        public static int GroesseNummer(Groesse groesse)
        {
            switch (groesse)
            {
                case Groesse.Eins: return 1;
                case Groesse.Zwei: return 2;
                case Groesse.Drei: return 3;
                case Groesse.Vier: return 4;
                case Groesse.Fuenf: return 5;
                case Groesse.Sechs: return 6;
            }

            return 0;
        }
    }
}

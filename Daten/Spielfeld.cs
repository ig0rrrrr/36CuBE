using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace _36CuBE.Daten
{
    internal class Spielfeld
    {

        private int MAX_ZEILEN = 6;
        
        public Feld[,] spielfeld = {
                { new Feld(Groesse.Sechs), new Feld(Groesse.Drei), new Feld(Groesse.Zwei), new Feld(Groesse.Vier), new Feld(Groesse.Fuenf), new Feld(Groesse.Eins) },
                { new Feld(Groesse.Vier), new Feld(Groesse.Fuenf), new Feld(Groesse.Eins), new Feld(Groesse.Sechs), new Feld(Groesse.Drei), new Feld(Groesse.Zwei) },
                { new Feld(Groesse.Eins), new Feld(Groesse.Zwei), new Feld(Groesse.Vier), new Feld(Groesse.Drei), new Feld(Groesse.Sechs), new Feld(Groesse.Fuenf) },
                { new Feld(Groesse.Zwei), new Feld(Groesse.Sechs), new Feld(Groesse.Drei), new Feld(Groesse.Fuenf), new Feld(Groesse.Eins), new Feld(Groesse.Vier) },
                { new Feld(Groesse.Drei), new Feld(Groesse.Eins), new Feld(Groesse.Fuenf), new Feld(Groesse.Zwei), new Feld(Groesse.Vier), new Feld(Groesse.Sechs) },
                { new Feld(Groesse.Fuenf), new Feld(Groesse.Vier), new Feld(Groesse.Sechs), new Feld(Groesse.Eins), new Feld(Groesse.Zwei), new Feld(Groesse.Drei) },
            };

        public Spielfeld kopiereDich()
        {
            Spielfeld ergebnis = new Spielfeld();

            for (int z = 0; z < MAX_ZEILEN; z++)
            {
                for (int s = 0; s < MAX_ZEILEN; s++)
                {
                    ergebnis.spielfeld[z, s].farbe = this.spielfeld[z, s].farbe;
                }
            }

            return ergebnis;
        }

        public bool setzeFarbe(int zeile, int spalte, Farbe farbe)
        {

            for (int z = 0; z < MAX_ZEILEN; z++)
            {
                if (this.spielfeld[z, spalte].farbe == farbe)
                {
                    return false;
                }
            }

            for (int s = 0; s < MAX_ZEILEN; s++)
            {
                if (this.spielfeld[zeile, s].farbe == farbe)
                {
                    return false;
                }
            }

            this.spielfeld[zeile, spalte].farbe = farbe;

            return true;
        }

        public void ausgabe()
        {
            for (int z = 0; z < MAX_ZEILEN; z++)
            {
                string zeile = "";
                for (int s = 0; s < MAX_ZEILEN; s++)
                {
                    zeile += spielfeld[z, s].ToString() + " ";
                }
                Console.WriteLine(zeile);
            }
        }

        public void aufbauKontrollieren()
        {
            Console.WriteLine("Jede Zeile darf jede Größe nur 1x haben");
            for (int z = 0; z < MAX_ZEILEN; z++)
            {
                int summe = 0;
                for (int s = 0; s < MAX_ZEILEN; s++)
                {
                    summe += Helper.GroesseNummer(spielfeld[z, s].groesse);
                }
                if (summe == 21) { 
                    Console.WriteLine("Zeile " + z + " alles ok");  
                } else
                {
                    Console.WriteLine("Zeile " + z + " gar nichts ok, die Summe ist " + summe);
                }
            }

            Console.WriteLine("Jede Spalte darf jede Größe nur 1x haben");
            for (int s = 0; s < MAX_ZEILEN; s++)
            {
                int summe = 0;
                for (int z = 0; z < MAX_ZEILEN; z++)
                {
                    summe += Helper.GroesseNummer(spielfeld[z, s].groesse);
                }
                if (summe == 21)
                {
                    Console.WriteLine("Spalte " + s + " alles ok");
                }
                else
                {
                    Console.WriteLine("Spalte " + s + " gar nichts ok, die Summe ist " + summe);
                }
            }
        }
    }
}

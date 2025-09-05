using _36CuBE.Daten;

Console.WriteLine("Hello Philipp!");
Spielfeld spielfeld = new Spielfeld();
spielfeld.ausgabe();
spielfeld.aufbauKontrollieren();

if (!spielfeld.setzeFarbe(0, 0, Farbe.Rot))
{
    Console.WriteLine("Geht nicht");
}

Spielfeld kopie = spielfeld.kopiereDich();

if (spielfeld.setzeFarbe(0, 1, Farbe.Blau))
{
    Console.WriteLine("Geht nicht");
}

if (spielfeld.setzeFarbe(0, 2, Farbe.Blau))
{
    Console.WriteLine("Geht nicht");
}



Console.WriteLine("Unser Spielfeld:");
spielfeld.ausgabe();

Console.WriteLine("Die Kopie unseres Spielfelds:");
kopie.ausgabe();

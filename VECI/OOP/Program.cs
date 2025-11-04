using System.Globalization;
using OOP;

Battery nohon = new Battery("AAA", 50);
Console.WriteLine($"Naboj baterie je {nohon.getNaboj()}%");
nohon.Naboj(60);
Console.WriteLine($"Naboj baterie je {nohon.getNaboj()}%");

Song song = new Song("Tequila", "Mexico guy", 324, "tequila");
Console.WriteLine(song.ShortInfo());
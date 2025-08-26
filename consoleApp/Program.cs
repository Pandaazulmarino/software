// See https://aka.ms/new-console-template for more information
using System.Security.Cryptography.X509Certificates;

Console.WriteLine("Hello, World!");

Musicos musico = new Musicos();
//var musico1 = new Musicos;

musico.id = 1;
musico.nombre = "Morat";
musico.reproduccion = 1.8m;
musico.grammy = true;
musico.ultimoAlbum = DateTime.Now;
musico.idioma = new Idiomas() { id = 1, nombre = "espanol" };

Console.WriteLine(musico.id);
Console.WriteLine(musico.nombre);
Console.WriteLine(musico.grammy);


public class Idiomas
{
    public int id;
    public string? nombre;
}
public class Musicos
{
    public int id;
    public string? nombre;
    public decimal reproduccion;
    public bool grammy;
    public DateTime ultimoAlbum;
    public Idiomas? idioma;

}

public class Grupos : Musicos
{
    public int integrantes;

}
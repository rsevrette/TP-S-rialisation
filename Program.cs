namespace TP_Sérialisation;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        GestionJeu gestion = new GestionJeu();
        gestion.AjouterJeux(new JeuVideo("cod","Infinity War",80));
        gestion.AjouterJeux(new JeuVideo("fortnite","aaaa",0));
        gestion.AjouterJeux(new JeuVideo("minecraft","Mojang",20));
        gestion.Afficher();

        gestion.SauverCSV("C:\\Users\\rsevrette\\Documents\\mes-projets\\projets-csharp\\TP-Sérialisation\\JeuVideo.csv");

        Console.WriteLine("\n___________________Charger CSV___________________");
        GestionJeu GestionJeux = new GestionJeu();
        GestionJeux.ChargerCSV("C:\\Users\\rsevrette\\Documents\\mes-projets\\projets-csharp\\TP-Sérialisation\\JeuVideo.csv");
        GestionJeux.Afficher();
    }
}

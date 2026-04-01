namespace TP_Sérialisation;

class Program
{
    static void Main(string[] args)
    {
        GestionJeu gestion = new GestionJeu();
        gestion.AjouterJeux(new JeuVideo("cod","Infinity War",80));
        gestion.AjouterJeux(new JeuVideo("fortnite","aaaa",0));
        gestion.AjouterJeux(new JeuVideo("minecraft","Mojang",20));
        gestion.Afficher();
        
    }
}

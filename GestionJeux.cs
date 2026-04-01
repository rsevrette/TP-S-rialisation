using System.IO;
class GestionJeu
{
    private List<JeuVideo> jeux;
    public GestionJeu()
    {
        jeux = new List<JeuVideo>();
    }
    public void AjouterJeux(JeuVideo jeu)
    {
        if (jeu == null)
        {
            Console.WriteLine("Erreur : le jeu ne peut pas être null.");
            return;
        }
        jeux.Add(jeu);
        Console.WriteLine($" Jeu {jeu.Titre} ajouté avec succès.");
    }
    public void SupprimerJeu(string titre)
    {
        for (int i = 0; i < jeux.Count; i++)
        {
            if (jeux[i].Titre.ToLower() == titre.ToLower())
            {
                jeux.RemoveAt(i);
                Console.WriteLine($"Jeu {titre} supprimé avec succès.");
                return;
            }
        }
        Console.WriteLine($"Jeu {titre} introuvable dans la liste.");
    }
    public void Afficher()
    {
        Console.WriteLine("Liste des jeux video: ");
        foreach (JeuVideo j in jeux)
        {
            Console.WriteLine($"Titre : {j.Titre} | Studio : {j.Studio} | Prix : {j.Prix} €");
        }
    }

    public void SauverCSV(string nom)
    {
        StreamWriter writer = new StreamWriter(nom);
        foreach (JeuVideo j in jeux)
        {
            writer.WriteLine(j.Titre + ";" +
                             j.Studio + ";" +
                             j.Prix + ";");
        }
        writer.Close();
    }

    public void ChargerCSV(string nom)
    {
        jeux.Clear();
        if (File.Exists(nom))
        {
            StreamReader reader = new StreamReader(nom);
            while (!reader.EndOfStream)
            {
                string ligne = reader.ReadLine();
                string[] morceaux = ligne.Split(';');
                JeuVideo j = new JeuVideo();
                j.Titre = morceaux[0];
                j.Studio = morceaux[1];
                j.Prix = double.Parse(morceaux[2]);
                jeux.Add(j);
            }
            reader.Close();
        }
    }
}
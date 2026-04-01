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
}
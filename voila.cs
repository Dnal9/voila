using System;
using System.Collections.Generic;

// ======================
//  CLASSE ABSTRAITE Employe
// ======================
abstract class Employe
{
    public void AfficherPoste()
    {
        Console.WriteLine();                         // ligne vide
        Console.Write(this.GetType().Name + " :");   // ex: "Cuisinier :"
    }

    public abstract void Travailler();

    public virtual void TousDansLeHall()
    {
        AfficherPoste();
        Console.WriteLine(" je suis dans le hall");
    }
}

// ======================
//  CLASSE Chef
// ======================
class Chef : Employe
{
    // Liste NON publique d'employés
    protected List<Employe> lesEmployes = new List<Employe>();

    public void AjouterEmploye(Employe e)
    {
        lesEmployes.Add(e);
    }

    public override void Travailler()
    {
        AfficherPoste();
        Console.WriteLine(" toute mon équipe au travail");

        foreach (Employe e in lesEmployes)
        {
            e.Travailler();
        }
    }

    public override void TousDansLeHall()
    {
        AfficherPoste();
        Console.WriteLine(" toute mon équipe dans le Hall");

        foreach (Employe e in lesEmployes)
        {
            e.TousDansLeHall();
        }
    }
}

// ======================
//  CLASSE ChefCuisinier
// ======================
class ChefCuisinier : Chef
{
    public Stack<string> Plat { get; set; } = new Stack<string>();

    public ChefCuisinier()
    {
        // 3 cuisiniers, 3 ingrédients différents
        AjouterEmploye(new Cuisinier("patates", this));
        AjouterEmploye(new Cuisinier("blé d'inde", this));
        AjouterEmploye(new Cuisinier("steak", this));
    }

    public override void Travailler()
    {
        // comportement de base d'un Chef
        base.Travailler();

        // Afficher tous les ingrédients du plat (la Stack)
        Console.WriteLine();
        Console.WriteLine("le souper est dans le plat :");

        bool first = true;
        foreach (string ingredient in Plat) // Stack parcourt du haut vers le bas
        {
            if (!first) Console.Write(" ");
            Console.Write(ingredient);
            first = false;
        }
        Console.WriteLine();
    }
}

// ======================
//  CLASSE ChefDuService
// ======================
class ChefDuService : Chef
{
    public ChefDuService()
    {
        // Ajoute 1 préposé et 1 portier à sa liste
        AjouterEmploye(new PreposeChambre());
        AjouterEmploye(new Portier());
    }
}

// ======================
//  CLASSE Cuisinier
// ======================
class Cuisinier : Employe
{
    public string Ingredient { get; set; }
    public Chef LeChef { get; set; }

    public Cuisinier(string ingredient, Chef leChef)
    {
        Ingredient = ingredient;
        LeChef = leChef;
    }

    public override void Travailler()
    {
        AfficherPoste();
        Console.WriteLine(" je fais " + Ingredient);

        // Ajouter l'ingrédient dans le plat du chef cuisinier
        ChefCuisinier chefCuisinier = LeChef as ChefCuisinier;
        if (chefCuisinier != null)
        {
            chefCuisinier.Plat.Push(Ingredient);
        }
    }
}

// ======================
//  CLASSE PreposeChambre
// ======================
class PreposeChambre : Employe
{
    public override void Travailler()
    {
        AfficherPoste();
        Console.WriteLine(" je fais les lits");
    }
}

// ======================
//  CLASSE Portier
// ======================
class Portier : Employe
{
    public override void Travailler()
    {
        AfficherPoste();
        Console.WriteLine(" j'ouvre la porte Bonjour je referme la porte");
    }

    public override void TousDansLeHall()
    {
        AfficherPoste();
        Console.WriteLine(" ma main est coincée sur la poignée de porte");
    }
}

// ======================
//  CLASSE Hotel
// ======================
class Hotel
{
    private List<Employe> lesEmployes = new List<Employe>();

    public Hotel()
    {
        // 2 employés : un ChefCuisinier et un ChefDuService
        lesEmployes.Add(new ChefCuisinier());
        lesEmployes.Add(new ChefDuService());
    }

    public void Ouvrir()
    {
        Console.WriteLine("l'hotel ouvre");
        Console.WriteLine();

        foreach (Employe e in lesEmployes)
        {
            e.Travailler();
            Console.WriteLine();
        }
    }

    public void Fermer()
    {
        Console.WriteLine();
        Console.WriteLine("l'hotel ferme");
        Console.WriteLine();

        foreach (Employe e in lesEmployes)
        {
            e.TousDansLeHall();
            Console.WriteLine();
        }
    }
}

// ======================
//  PROGRAM.cs  (main)
// ======================
class Program
{
    static void Main(string[] args)
    {
        Hotel h = new Hotel();
        h.Ouvrir();
        h.Fermer();

        Console.ReadLine(); // optionnel pour garder la console ouverte
    }
}

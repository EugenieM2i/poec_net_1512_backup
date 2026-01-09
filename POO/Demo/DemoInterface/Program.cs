

using Demo05Interface.Classes;

void Start()
{
    while (true)
    {
        Console.WriteLine("=== menu ===");
        Console.WriteLine("1 - affichage Basic");
        Console.WriteLine("2 - affichage Complet");

        string entry = Console.ReadLine();

        IAffichage affichage;

        switch (entry)
        {
            case "1":
                affichage = new AffichageBasique();
                break;
            case "2":
                affichage = new AffichageComplet();
                break;
            default:
                return;
        }

        affichage.AfficherMessageBienvenue();
        affichage.AfficherLaDate();
        affichage.AfficherLaClasse();
        }



}

Start();
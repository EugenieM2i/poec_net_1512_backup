using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo05Interface.Classes
{
    internal class AffichageComplet : IAffichage
    {
        public void AfficherLaClasse()
        {
            Console.WriteLine($"La classe dans la quelle nous somme est : {base.GetType().Name} et a pour namespace : {base.GetType().Namespace}") ;
        }

        public void AfficherLaDate()
        {
            Console.WriteLine("La date est : "+DateTime.Now );
        }

        public void AfficherMessageBienvenue()
        {
            Console.WriteLine("Bienvenue sur notre page d'information !");
        }
    }
}

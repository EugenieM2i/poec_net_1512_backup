using System;
using System.Collections.Generic;
using System.Text;

namespace Demo05Interface.Classes
{
    internal class AffichageBasique : IAffichage
    {
        public void AfficherLaClasse()
        {
            Console.WriteLine(base.GetType().Name);
        }

        public void AfficherLaDate()
        {
            Console.WriteLine(DateTime.Now.ToString("dd/MM/yyyy"));
        }

        public void AfficherMessageBienvenue()
        {
            Console.WriteLine("Bienvenue");
        }
    }
}

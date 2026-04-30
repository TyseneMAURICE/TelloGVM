using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TelloLibrary;

namespace ProgramTello
{
    public class ProgrammeTello
    {

        // fait atterir le drone si la batterie est inférieure à 10%
        public bool checkBatterieFaible(Tello drone)
        {

            int batterie = int.Parse(drone.Battery());
            bool batterieFaible = false;

            if (batterie < 10)
            {
                Console.WriteLine("Batterie faible : " + drone.Battery() + "% restant");
                Console.WriteLine("atterissage d'urgence en cours...");
                Console.ReadLine();
                batterieFaible = true;
            }
            return batterieFaible;
        }
    }
}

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
        TelloLibrary.Tello drone;

        //// connecte le Tello et renvoie son pourcentage de batterie
        //public void connectionTello(String ipDrone)
        //{
        //    Console.WriteLine("tentative de connection sur : " + ipDrone);
        //    drone = new TelloLibrary.Tello(ipDrone);

        //    Console.WriteLine("Le drone à : " + drone.Battery() + "% restant");
        //    Console.ReadLine();
        //}


        // fait atterir le drone si la batterie est inférieure à 10%
        public bool checkBatterieFaible()
        {
            int batterie = int.Parse(drone.Battery());
            bool batterieFaible = false;

            if (batterie < 10)
            {
                Console.WriteLine("Batterie faible : " + drone.Battery() + "% restant");
                Console.WriteLine("atterissage d'urgence en cours...");
                Console.ReadLine();
                drone.Land();
                batterieFaible = true;
            }
            return batterieFaible;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TelloLibrary;

namespace TelloConsole
{
    internal class TelloVol
    {

        //---------[ MOUVEMENT ]---------\\
        //Déplacement horizontal
        public static void MouvementAvant(int distance, Tello drone)
        {
            if (drone.MoveForward(distance) == Tello.Response.OK)
            {
                Console.WriteLine("/!\\Mouvement avant executé.");
            }
        }
        public static void MouvementArriere(int distance, Tello drone)
        {
            if (drone.MoveBackward(distance) == Tello.Response.OK)
            {
                Console.WriteLine("/!\\Mouvement arrière executé.");
            }
        }
        public static void MouvementGauche(int distance, Tello drone)
        {
            if (drone.MoveLeft(distance) == Tello.Response.OK)
            {
                Console.WriteLine("/!\\Mouvement de gauche executé.");
            }
        }
        public static void MouvementDroite(int distance, Tello drone)
        {
            if (drone.MoveRight(distance) == Tello.Response.OK)
            {
                Console.WriteLine("/!\\Mouvement de droite executé.");
            }
        }

        //Déplacement vertical
        public static void MouvementHaut(int distance, Tello drone)
        {
            if (drone.MoveRight(distance) == Tello.Response.OK)
            {
                Console.WriteLine("/!\\Mouvement vers le haut executé.");
            }
        }
        public static void MouvementBas(int distance, Tello drone)
        {
            if (drone.MoveRight(distance) == Tello.Response.OK)
            {
                Console.WriteLine("/!\\Mouvement de droite executé.");
            }
        }

        //Rotation
        public static void RotationGauche(int degres, Tello drone)
        {
            if (drone.TurnClockwise(degres) == Tello.Response.OK)
            {
                Console.WriteLine("/!\\Rotation vers la gauche executé.");
            }
        }
        public static void RotationDroite(int degres, Tello drone)
        {
            if (drone.TurnCounterClockwise(degres) == Tello.Response.OK)
            {
                Console.WriteLine("/!\\Rotation vers la droite executé.");
            }
        }
        //Distance
        public static int AugmenterLaDistance(int distance)
        {
            Console.WriteLine("/!\\Distance augmenté.");
            distance = distance + 10;
            Console.WriteLine("Distance = " + distance);
            return (distance);
        }

        public static int DiminuerLaDistance(int distance)
        {
            Console.WriteLine("/!\\Distance diminué.");
            distance = distance - 10;
            Console.WriteLine("Distance = " + distance);
            return (distance);
        }

    }
}

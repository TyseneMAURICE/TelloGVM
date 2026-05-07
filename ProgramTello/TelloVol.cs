using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TelloLibrary;

namespace ProgramTello
{
    public class TelloVol
    {

     //---------[ MOUVEMENT ]---------\\
        //Déplacement horizontal
        public void MouvementAvant(int distance, Tello drone) {
            if (drone.MoveForward(distance) == Tello.Response.OK)
            {

                Console.WriteLine(">>>Mouvement avant executé.");
            }
        }
        public void MouvementArriere(int distance, Tello drone) {
            if (drone.MoveBackward(distance) == Tello.Response.OK)
            {
                Console.WriteLine(">>>Mouvement arrière executé.");
            }
        }
        public void MouvementGauche(int distance, Tello drone) {
            if (drone.MoveLeft(distance) == Tello.Response.OK)
            {
                Console.WriteLine(">>>Mouvement de gauche executé.");
            }
        }
        public void MouvementDroite(int distance, Tello drone) {
            if (drone.MoveRight(distance) == Tello.Response.OK)
            {
                Console.WriteLine(">>>Mouvement de droite executé.");
            }
        }

        //Déplacement vertical
        public void MouvementHaut(int distance, Tello drone) {
            if (drone.MoveUp(distance) == Tello.Response.OK)
            {
                Console.WriteLine(">>>Mouvement vers le haut executé.");
            }
        }
        public void MouvementBas(int distance, Tello drone) {
            if (drone.MoveDown(distance) == Tello.Response.OK)
            {
                Console.WriteLine(">>>Mouvement vers le bas executé.");
            }
        }

        //Rotation
        public void RotationGauche(int degres, Tello drone) {
        if (drone.TurnCounterClockwise(degres) == Tello.Response.OK)
            {
                Console.WriteLine(">>>Rotation vers la gauche executé.");
            }
        }
        public void RotationDroite(int degres, Tello drone) {
            if (drone.TurnClockwise(degres) == Tello.Response.OK)
            {
                Console.WriteLine(">>>Rotation vers la droite executé.");
            }
        }

        //Distance
        public int AugmenterLaDistance(int distance)
        {
            Console.WriteLine(">>>Distance augmenté.");
            distance = distance + 10;
            Console.WriteLine(">>>Distance = " + distance);
            return (distance);
        }

        public int DiminuerLaDistance(int distance)
        {
            Console.WriteLine(">>>Distance diminué.");
            distance = distance - 10;
            Console.WriteLine(">>>Distance = " + distance);
            return (distance);
        }

    }
}

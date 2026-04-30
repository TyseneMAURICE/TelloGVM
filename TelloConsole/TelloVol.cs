using System;
using System.Collections.Generic;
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
        public static void MouvementAvant(int distance, Tello drone) {
        drone.MoveForward(distance);
        }
        public static void MouvementArriere(int distance, Tello drone) {
        drone.MoveBackward(distance);
        }
        public static void MouvementGauche(int distance, Tello drone) {
        drone.MoveLeft(distance);
        }
        public static void MouvementDroite(int distance, Tello drone) {
        drone.MoveRight(distance);
        }

        //Déplacement vertical
        public static void MouvementHaut(int distance, Tello drone) {
        drone.MoveUp(distance);
        }
        public static void MouvementBas(int distance, Tello drone) {
        drone.MoveDown(distance);
        }

        //Rotation
        public static void RotationGauche(int degres, Tello drone) {
        drone.TurnClockwise(degres);
        }
        public static void RotationDroite(int degres, Tello drone) {
        drone.TurnCounterClockwise(degres);
        }

    }
}

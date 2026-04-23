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

        //TOUT FAUX §
     //---------[ MOUVEMENT ]---------\\
        //Déplacement horizontal
        public void MouvementAvant(int Distance, TelloLibrary.Tello Drone) {
        Drone.MoveForward(Distance);
        }
        public void MouvementArriere(int Distance,TelloLibrary.Tello Drone) {
        Drone.MoveBackward(Distance);
        }
        public void MouvementGauche(int Distance, TelloLibrary.Tello Drone) {
        Drone.MoveLeft(Distance);
        }
        public void MouvementDroite(int Distance, TelloLibrary.Tello Drone) {
        Drone.MoveRight(Distance);
        }

        //Déplacement vertical
        public void MouvementHaut(int Distance, TelloLibrary.Tello Drone) {
        Drone.MoveUp(Distance);
        }
        public void MouvementBas(int Distance, TelloLibrary.Tello Drone) {
        Drone.MoveDown(Distance);
        }

        //Rotation
        public void RotationGauche(int Degres, TelloLibrary.Tello Drone) {
        Drone.TurnClockwise(Degres);
        }
        public void RotationDroite(int Degres, TelloLibrary.Tello Drone) { 
        Drone.TurnCounterClockwise(Degres);
        }

    }
}

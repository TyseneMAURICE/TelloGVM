using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TelloLibrary;
using ProgramTello;

namespace ProgramTello
{
    public class mouvementDuDrone
    {
        private Tello _drone;

        public mouvementDuDrone(Tello drone ) 
        { 
            _drone = drone;
        } //Constructeur

     //---------[ MOUVEMENT ]---------\\
        //Déplacement horizontal
        public void MouvementAvant(int distance) {
            if (_drone.MoveForward(distance) == Tello.Response.OK)
            {
            }
        }
        public void MouvementArriere(int distance) {
            if (_drone.MoveBackward(distance) == Tello.Response.OK)
            {
            }
        }
        public void MouvementGauche(int distance) {
            if (_drone.MoveLeft(distance) == Tello.Response.OK)
            {

            }
        }
        public void MouvementDroite(int distance) {
            if (_drone.MoveRight(distance) == Tello.Response.OK)
            {

            }
        }

        //Déplacement vertical
        public void MouvementHaut(int distance) {
            if (_drone.MoveUp(distance) == Tello.Response.OK)
            {

            }
        }
        public void MouvementBas(int distance) {
            if (_drone.MoveDown(distance) == Tello.Response.OK)
            {

            }
        }

        //Rotation
        public void RotationGauche(int degres) {
        if (_drone.TurnCounterClockwise(degres) == Tello.Response.OK)
            {
        
            }
        }
        public void RotationDroite(int degres) {
            if (_drone.TurnClockwise(degres) == Tello.Response.OK)
            {

            }
        }

        //Distance
        public int AugmenterLaDistance(int distance)
        {

            distance = distance + 10;

            return (distance);
        }

        public int DiminuerLaDistance(int distance)
        {

            distance = distance - 10;

            return (distance);
        }

    }
}

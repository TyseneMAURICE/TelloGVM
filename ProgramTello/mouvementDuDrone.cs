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
                Protocole.afficherInfo(">>>Mouvement avant executé.");
            }
        }
        public void MouvementArriere(int distance) {
            if (_drone.MoveBackward(distance) == Tello.Response.OK)
            {
                Protocole.afficherInfo(">>>Mouvement arrière executé.");
            }
        }
        public void MouvementGauche(int distance) {
            if (_drone.MoveLeft(distance) == Tello.Response.OK)
            {
                Protocole.afficherInfo(">>>Mouvement vers la gauche executé.");
            }
        }
        public void MouvementDroite(int distance) {
            if (_drone.MoveRight(distance) == Tello.Response.OK)
            {
                Protocole.afficherInfo(">>>Mouvement vers la droite executé.");
            }
        }

        //Déplacement vertical
        public void MouvementHaut(int distance) {
            if (_drone.MoveUp(distance) == Tello.Response.OK)
            {
                Protocole.afficherInfo(">>>Mouvement vers le haut executé.");
            }
        }
        public void MouvementBas(int distance) {
            if (_drone.MoveDown(distance) == Tello.Response.OK)
            {
                Protocole.afficherInfo(">>>Mouvement vers le bas executé.");
            }
        }

        //Rotation
        public void RotationGauche(int degres) {
        if (_drone.TurnCounterClockwise(degres) == Tello.Response.OK)
            {
                Protocole.afficherInfo(">>>Rotation vers la gauche");
            }
        }
        public void RotationDroite(int degres) {
            if (_drone.TurnClockwise(degres) == Tello.Response.OK)
            {
                Protocole.afficherInfo(">>>Rotation vers la droite");
            }
        }

        //Distance
        public int AugmenterLaDistance(int distance)
        {
            distance = distance + 10;
            Protocole.afficherInfo(">>>Distance augmenté.");
            Protocole.afficherInfo(">>>Distance = " + distance);
            return (distance);
        }

        public int DiminuerLaDistance(int distance)
        {
            distance = distance - 10;
            Protocole.afficherInfo(">>>Distance diminué.");
            Protocole.afficherInfo(">>>Distance = " + distance);
            return (distance);
        }

    }
}

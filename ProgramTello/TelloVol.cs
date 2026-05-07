using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TelloLibrary;
using ProgramTello;

namespace ProgramTello
{
    public class TelloVol
    {
        //---------[ MOUVEMENT ]---------\\
        //Déplacement horizontal
        public void MouvementAvant(int distance, Tello drone) {
            if (drone.MoveForward(distance) == Tello.Response.OK)
            {
                ProgrammeTello programmeTello = new ProgrammeTello();
                programmeTello.afficherInfo(">>>Mouvement avant executé.");
            }
        }
        public void MouvementArriere(int distance, Tello drone) {
            if (drone.MoveBackward(distance) == Tello.Response.OK)
            {
                ProgrammeTello programmeTello = new ProgrammeTello();
                programmeTello.afficherInfo(">>>Mouvement arrière executé.");
            }
        }
        public void MouvementGauche(int distance, Tello drone) {
            if (drone.MoveLeft(distance) == Tello.Response.OK)
            {
                ProgrammeTello programmeTello = new ProgrammeTello();
                programmeTello.afficherInfo(">>>Mouvement de gauche executé.");
            }
        }
        public void MouvementDroite(int distance, Tello drone) {
            if (drone.MoveRight(distance) == Tello.Response.OK)
            {
                ProgrammeTello programmeTello = new ProgrammeTello();
                programmeTello.afficherInfo(">>>Mouvement de droite executé.");
            }
        }

        //Déplacement vertical
        public void MouvementHaut(int distance, Tello drone) {
            if (drone.MoveUp(distance) == Tello.Response.OK)
            {
                ProgrammeTello programmeTello = new ProgrammeTello();
                programmeTello.afficherInfo(">>>Mouvement vers le haut executé.");
            }
        }
        public void MouvementBas(int distance, Tello drone) {
            if (drone.MoveDown(distance) == Tello.Response.OK)
            {
                ProgrammeTello programmeTello = new ProgrammeTello();
                programmeTello.afficherInfo(">>>Mouvement de droite executé.");
            }
        }

        //Rotation
        public void RotationGauche(int degres, Tello drone) {
        if (drone.TurnCounterClockwise(degres) == Tello.Response.OK)
            {
                ProgrammeTello programmeTello = new ProgrammeTello();
                programmeTello.afficherInfo(">>>Rotation vers la gauche executé.");
            }
        }
        public void RotationDroite(int degres, Tello drone) {
            if (drone.TurnClockwise(degres) == Tello.Response.OK)
            {
                ProgrammeTello programmeTello = new ProgrammeTello();
                programmeTello.afficherInfo(">>>Rotation vers la droite executé.");
            }
        }

        //Distance
        public int AugmenterLaDistance(int distance)
        {
            ProgrammeTello programmeTello = new ProgrammeTello();
            programmeTello.afficherInfo(">>>Distance augmenté.");
            distance = distance + 10;
            programmeTello.afficherInfo(">>>Distance = " + distance);
            return (distance);
        }

        public int DiminuerLaDistance(int distance)
        {
            ProgrammeTello programmeTello = new ProgrammeTello();
            programmeTello.afficherInfo(">>>Distance diminué.");
            distance = distance - 10;
            programmeTello.afficherInfo(">>>Distance = " + distance);
            return (distance);
        }

    }
}

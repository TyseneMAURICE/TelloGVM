using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using TelloLibrary;

namespace ProgramTello
{
    public class TelloBuildFly
    {
        public static void lectureFichier(string cheminDuFichier)
        {
           // if(cheminDuFichier) //Verifier si le chemin existe
        }
        public static void FiltrerFichier(string commandeDeVolUtilisateur, Tello drone)
        {
            //-----[ Variables ]-----\\
            string[] commandeDeVol;
            int distance = 20;
            int degres = 45;

            //-----[ Changement du commandeDeVol ]-----\\
            commandeDeVolUtilisateur = commandeDeVolUtilisateur.ToLower();
            commandeDeVolUtilisateur = commandeDeVolUtilisateur.Trim();
            commandeDeVol = commandeDeVolUtilisateur.Split(' ');

            //-----[ Filtrer les commandes ]-----\\
            degres = distance = int.Parse(commandeDeVol[1]);

            switch (commandeDeVol[0])
            {
                case "avancer":
                    TelloVol.MouvementAvant(distance, drone);
                    break;

                case "reculer":
                    TelloVol.MouvementArriere(distance, drone);
                    break;

                case "droite":
                    TelloVol.MouvementDroite(distance, drone);
                    break;

                case "gauche":
                    TelloVol.MouvementGauche(distance, drone);
                    break;

                case "monter":
                    TelloVol.MouvementHaut(distance, drone);
                    break;

                case "descendre":
                    TelloVol.MouvementBas(distance, drone);
                    break;
                case "tourner":
                    TelloVol.RotationDroite(degres, drone);
                    break;
            }
        }
    }
}

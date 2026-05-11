using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using TelloLibrary;
using System.Runtime.ConstrainedExecution;

namespace ProgramTello
{
    public class TelloBuildFly
    {
        public string[] lectureFichier(string cheminDuFichier)
        {
            if (!File.Exists(cheminDuFichier)){
                Console.WriteLine("/!\\Erreur de fichier, fichier introuvable");
            } //Verifier si le chemin existe
            string[] commandeDeVolUtilisateur = File.ReadAllLines(cheminDuFichier);
            Console.WriteLine(">>>Fichier trouvé");
            for (int i = 0; i < commandeDeVolUtilisateur.Length; i++)
            {
                Console.WriteLine(commandeDeVolUtilisateur[i]);
            }

                return commandeDeVolUtilisateur;
        } 

        public void nombreDeLigne(string cheminDuFichier)
        {
            int nombreDeLigne = 0;
            string[] commandeDeVolUtilisateur = File.ReadAllLines(cheminDuFichier);
            Console.WriteLine(">>>Nombre d'instruction: " + commandeDeVolUtilisateur.Length);
            nombreDeLigne = commandeDeVolUtilisateur.Length;
        }

        public void FiltrerFichier(string[] commandeDeVolUtilisateur)
        {
            //-----[ Variables ]-----\\
            string[] commandeDeVol;
            string mouvement;
            string distance;
            string repetition;

            for (int i = 0; i < commandeDeVolUtilisateur.Length; i++)
            {
                //-----[ Changement du commandeDeVol ]-----\\
                commandeDeVolUtilisateur[i] = commandeDeVolUtilisateur[i].ToLower();
                commandeDeVolUtilisateur[i] = commandeDeVolUtilisateur[i].Trim();
                commandeDeVol = commandeDeVolUtilisateur[i].Split(' ');
                commandeDeVol[0].Trim();
                commandeDeVol[1].Trim();
                commandeDeVol[2].Trim();
                commandeDeVol[3].Trim();

                //-----[ Filtrer les commandes ]-----\\

                mouvement = commandeDeVol[0];
                distance = commandeDeVol[1];
                repetition = "1";
                if (commandeDeVol[0] == "répéter")
                {
                    mouvement = commandeDeVol[2];
                    distance = commandeDeVol[3];
                    repetition = commandeDeVol[2];
                 TraductionCommandeDeVol(mouvement, distance, repetition);
                } 
                else {
                    TraductionCommandeDeVol(mouvement, distance, repetition);
                }//Vérifie si il y a une répétition


            }
        }

        public void TraductionCommandeDeVol(string commandeDeVol, string distance_degres, string s_repetition)
        {

            String ipAddress = "192.168.10.1";
            Tello drone = new Tello(ipAddress); //Connection du Tello
            mouvementDuDrone mouvementDuDrone = new mouvementDuDrone(drone);

            int MAXIMUM_DISTANCE = 500; //En Cm
            int MINIMUM_DISTANCE = 20; //En Cm

            int distance = int.Parse(distance_degres); ;
            int degres = int.Parse(distance_degres); ;
            int repetition = int.Parse(s_repetition);

            if ((distance < MINIMUM_DISTANCE) || (distance > MAXIMUM_DISTANCE))
            {
                if (distance < MINIMUM_DISTANCE)
                {
                    distance = MINIMUM_DISTANCE;
                }
                else
                {
                    distance = MAXIMUM_DISTANCE;
                }
            } //Vérification de la distance saisi par l'utilisateur est correcte
            if (degres < 0)
            {
                degres = degres * (-1);
                commandeDeVol = "tournerAgauche";
            } //Drone refuse les chiffres négatif donc passage de tourner à droite -> tourner à gauche

            for (int i = 0; i < repetition; i++)
            {
                switch (commandeDeVol)
                {
                    case "avancer":
                        mouvementDuDrone.MouvementAvant(distance);
                        break;

                    case "reculer":
                        mouvementDuDrone.MouvementArriere(distance);
                        break;

                    case "droite":
                        mouvementDuDrone.MouvementDroite(distance);
                        break;

                    case "gauche":
                        mouvementDuDrone.MouvementGauche(distance);
                        break;

                    case "monter":
                        mouvementDuDrone.MouvementHaut(distance);
                        break;

                    case "descendre":
                        mouvementDuDrone.MouvementBas(distance);
                        break;
                    case "tourner":
                        mouvementDuDrone.RotationDroite(degres);
                        break;
                    case "tournerAgauche":
                        mouvementDuDrone.RotationGauche(degres);
                        break;
                } 
            } //Traduction de la commande de vol
        }
    }
}

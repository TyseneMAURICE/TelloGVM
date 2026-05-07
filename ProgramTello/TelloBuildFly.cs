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

        public void FiltrerFichier(string[] commandeDeVolUtilisateur, Tello drone)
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
                 TraductionCommandeDeVol(mouvement, distance, repetition, drone);
                } 
                else {
                    TraductionCommandeDeVol(mouvement, distance, repetition, drone);
                }//Vérifie si il y a une répétition


            }
        }

        public void TraductionCommandeDeVol(string commandeDeVol, string distance_degres, string s_repetition, Tello drone)
        {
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
                    case "tournerAgauche":
                        TelloVol.RotationGauche(degres, drone);
                        break;
                } //Traduction des commandes de vol
            } //Traduction de la commande de vol
        }
    }
}

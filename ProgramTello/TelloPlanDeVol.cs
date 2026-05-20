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
    public class TelloPlanDeVol
    {
        int distanceParcourue = 0; 
        public string[] lectureFichier(string cheminDuFichier)
        {
            cheminDuFichier = cheminDuFichier.Replace("\"", "").Trim();
            string[] commandeDeVolUtilisateur = File.ReadAllLines(cheminDuFichier);
            if (!File.Exists(cheminDuFichier))
            {
                Console.WriteLine("/!\\Erreur de fichier, fichier introuvable");
            } //Verifier si le chemin existe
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
            cheminDuFichier = cheminDuFichier.Replace("\"", "").Trim();
            string[] commandeDeVolUtilisateur = File.ReadAllLines(cheminDuFichier);
            Console.WriteLine(">>>Nombre d'instruction: " + commandeDeVolUtilisateur.Length);
            nombreDeLigne = commandeDeVolUtilisateur.Length;
        }

        public void ExecutionDuFichier(string[] commandeDeVolUtilisateur, Tello drone)
        {
            Protocole programTello = new Protocole(drone);

            //-----[ Variables ]-----\\
            string[] commandeDeVol;
            string mouvement;
            string distance;
            int repetition;
            const int CHIFFRE_PAIR = 2;

            string condition = "batterie";
            string signe = "==";
            int conditionChiffre = 0;

            int niveauDeBatterie = 0;
            int hauteurDuDrone = 0;
            int tempDeVol = 0;

            for (int i = 0; i < commandeDeVolUtilisateur.Length; i++)
            {
                //-----[ Changement du commandeDeVol ]-----\\
                commandeDeVolUtilisateur[i] = commandeDeVolUtilisateur[i].ToLower();
                commandeDeVolUtilisateur[i] = commandeDeVolUtilisateur[i].Trim();
                commandeDeVol = commandeDeVolUtilisateur[i].Split(' ');

                //-----[ Filtrer les commandes ]-----\\          

                if (!(commandeDeVol.Length == 1))
                {
                    if (commandeDeVol[0] == "répéter")
                    {
                        if (commandeDeVol[commandeDeVol.Length - 4] == "si")
                        {

                            Console.WriteLine("Distance parcourue: " + distanceParcourue);
                            condition = commandeDeVol[commandeDeVol.Length - 3];
                            signe = commandeDeVol[commandeDeVol.Length - 2];
                            conditionChiffre = int.Parse(commandeDeVol[commandeDeVol.Length - 1]);

                            if (!(drone.Battery() == "FAIL"))
                            {
                                niveauDeBatterie = int.Parse(drone.Battery());
                            }
                            else
                            {
                                Console.WriteLine("/!\\Niveau de batterie inconnue");
                            }
                            hauteurDuDrone = programTello.distaneToGround();
                            tempDeVol = programTello.flyOfTime();

                            switch (signe)
                            {
                                case ">":
                                    signe = ">";
                                    break;

                                case "<":
                                    signe = "<";
                                    break;

                                case "=":
                                    signe = "==";
                                    break;

                                case ">=":
                                    signe = ">=";
                                    break;

                                case "<=":
                                    signe = "<=";
                                    break;

                            }
                            switch (condition)
                            {
                                case "batterie":

                                    while (TestRepetitionCondition(niveauDeBatterie, signe, conditionChiffre))
                                    {
                                        for (int y = 1; y < commandeDeVol.Length - 3; y = y + CHIFFRE_PAIR)
                                        {

                                            TraductionCommandeDeVol(commandeDeVol[y], commandeDeVol[y + 1], drone);
                                            if (!TestRepetitionCondition(niveauDeBatterie, signe, conditionChiffre))
                                            {
                                                break;
                                            }
                                        }
                                    }

                                    break;//Niveau de batterie

                                case "hauteur":
                                    while (TestRepetitionCondition(hauteurDuDrone, signe, conditionChiffre))
                                    {
                                        for (int y = 1; y < commandeDeVol.Length - 3; y = y + CHIFFRE_PAIR)
                                        {
                                            TraductionCommandeDeVol(commandeDeVol[y], commandeDeVol[y + 1], drone);
                                            if (!TestRepetitionCondition(hauteurDuDrone, signe, conditionChiffre))
                                            {
                                                break;
                                            }
                                        }
                                    }
                                    break;//Hauteur

                                case "distance":

                                    while (TestRepetitionCondition(distanceParcourue, signe, conditionChiffre))
                                    {
                                        for (int y = 1; y < commandeDeVol.Length - 3; y = y + CHIFFRE_PAIR)
                                        {

                                            TraductionCommandeDeVol(commandeDeVol[y], commandeDeVol[y + 1], drone);
                                            if (!TestRepetitionCondition(distanceParcourue, signe, conditionChiffre))
                                            {
                                                break;
                                            }
                                        }
                                    }
                                    break;//Distance = distance parcourue

                                case "temp":


                                    while (TestRepetitionCondition(tempDeVol, signe, conditionChiffre))
                                    {
                                        for (int y = 1; y < commandeDeVol.Length - 3; y = y + CHIFFRE_PAIR)
                                        {

                                            TraductionCommandeDeVol(commandeDeVol[y], commandeDeVol[y + 1], drone);
                                            if (!TestRepetitionCondition(tempDeVol, signe, conditionChiffre))
                                            {
                                                break;
                                            }
                                        }
                                    }
                                    break;//Temp de vol
                            }
                        } //Repetition avec condition
                        else
                        {
                            Console.WriteLine(commandeDeVol[1]);
                            repetition = int.Parse(commandeDeVol[1]);
                            for (int j = 0; j < repetition; j++)
                            {
                                for (int y = 2; y < commandeDeVol.Length; y = y + CHIFFRE_PAIR)
                                {
                                    mouvement = commandeDeVol[y].Trim();
                                    distance = commandeDeVol[y + 1].Trim();
                                    TraductionCommandeDeVol(mouvement, distance, drone);
                                }
                            }
                        }


                    }
                    else
                    {
                        mouvement = commandeDeVol[0];
                        distance = commandeDeVol[1];
                        TraductionCommandeDeVol(mouvement, distance, drone);

                    }//Aucune repetition
                     //Modèle de répétition: Repeter {Nombre de repetition} {Action}
                } //Commande de base
                else //Démarrer ou arrêter le drone
                {
                    TraductionCommandeDeVol(commandeDeVol[0], "0", drone);
                }
            }
        }

        public bool TestRepetitionCondition(int valeur1, string signe, int valeur2)
        {
            bool test = false;
            switch (signe)
            {
                case "<":
                    if (valeur1 < valeur2)
                    {
                        test = true;
                    }
                    break;
                case ">":
                    if (valeur1 > valeur2)
                    {
                        test = true;
                    }
                    break;
                case "==":
                    if (valeur1 == valeur2)
                    {
                        test = true;
                    }
                    break;
                case "<=":
                    if (valeur1 <= valeur2)
                    {
                        test = true;
                    }
                    break;
                case ">=":
                    if (valeur1 >= valeur2)
                    {
                        test = true;
                    }
                    break;
            }return test;
        } //Test pour le while de la repetition avec condition

        public void TraductionCommandeDeVol(string commandeDeVol, string distance_degres, Tello drone)
        {
            mouvementDuDrone telloVol = new mouvementDuDrone(drone);

            int MAXIMUM_DISTANCE = 500; //En Cm
            int MINIMUM_DISTANCE = 20; //En Cm
            String unite = "Cm";

            int distance = int.Parse(distance_degres);
            int degres = int.Parse(distance_degres);

            if (commandeDeVol != "répéter")
            {
                if (commandeDeVol != "tourner")
                {
                    if (commandeDeVol != "démarrer")
                    {
                        if (commandeDeVol != "arrêter")
                        {
                            if ((distance < MINIMUM_DISTANCE) || (distance > MAXIMUM_DISTANCE))
                            {
                                if (distance < MINIMUM_DISTANCE)
                                {
                                    distance = MINIMUM_DISTANCE; // Mettre une erreur
                                    Console.WriteLine("/!\\ Distance inférieur à " + MINIMUM_DISTANCE + unite + " Action faite -> " + commandeDeVol);
                                }
                                else
                                {
                                    distance = MAXIMUM_DISTANCE; // Mettre une erreur
                                    Console.WriteLine("/!\\ Distance supérieur à " + MAXIMUM_DISTANCE + unite + " Action faite -> " + commandeDeVol);
                                }
                            }
                        }
                    }
                }
            }//Vérification de la distance saisi par l'utilisateur est correcte
            if (degres < 0)
            {
                degres = degres * (-1);
                commandeDeVol = "tournerAgauche";
            } //Drone refuse les chiffres négatif donc passage de tourner à droite -> tourner à gauche

                switch (commandeDeVol)
                {
                    case "avancer":
                        telloVol.MouvementAvant(distance);
                        distanceParcourue = distanceParcourue + distance;
                        break;
                    case "reculer":
                        telloVol.MouvementArriere(distance);
                        distanceParcourue = distanceParcourue + distance;
                        break;
                    case "droite":
                        telloVol.MouvementDroite(distance);
                        distanceParcourue = distanceParcourue + distance;
                        break;
                    case "gauche":
                        telloVol.MouvementGauche(distance);
                        distanceParcourue = distanceParcourue + distance;
                        break;

                    case "monter":
                        telloVol.MouvementHaut(distance);
                        break;
                    case "descendre":
                        telloVol.MouvementBas(distance);
                        break;

                    case "tourner":
                        telloVol.RotationDroite(degres);
                        break;
                    case "tournerAgauche":
                        telloVol.RotationGauche(degres);
                        break;

                    case "démarrer":
                        drone.Land();
                        break;
                    case "arrêter":
                        drone.TakeOff();
                        break;
            } //Traduction de la commande de vol
            } 
        }
    }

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
        public static string[] lectureFichier(string cheminDuFichier)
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

        public static void nombreDeLigne(string cheminDuFichier)
        {
            int nombreDeLigne = 0;
            string[] commandeDeVolUtilisateur = File.ReadAllLines(cheminDuFichier);
            Console.WriteLine(">>>Nombre d'instruction: " + commandeDeVolUtilisateur.Length);
            nombreDeLigne = commandeDeVolUtilisateur.Length;
        }

        public static void FiltrerFichier(string[] commandeDeVolUtilisateur, Tello drone)
        {
            //-----[ Variables ]-----\\
            string[] commandeDeVol;
            int distance = 20;
            int degres = 45;

            for (int i = 0; i < commandeDeVolUtilisateur.Length; i++)
            {
                //-----[ Changement du commandeDeVol ]-----\\
                commandeDeVolUtilisateur[i] = commandeDeVolUtilisateur[i].ToLower();
                commandeDeVolUtilisateur[i] = commandeDeVolUtilisateur[i].Trim();
                commandeDeVol = commandeDeVolUtilisateur[i].Split(' ');
                commandeDeVol[0].Trim();
                commandeDeVol[1].Trim();

                //-----[ Filtrer les commandes ]-----\\
                degres = distance = int.Parse(commandeDeVol[1]);

                if (degres < 0)
                {
                    Console.WriteLine(degres);
                    degres = degres * (-1);
                    Console.WriteLine(degres);
                    commandeDeVol[0] = "tournerAgauche";
                }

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
                    case "tournerAgauche":
                        TelloVol.RotationGauche(degres, drone);
                        break;
                }
            }
        }
    }
}

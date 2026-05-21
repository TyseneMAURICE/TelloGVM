using ProgramTello;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using TelloLibrary;
using static System.Net.Mime.MediaTypeNames;

namespace TelloConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //-----[ VARIABLES ]-----\\
            String ipAddress = "192.168.10.1";
            String cheminFichierPlanDeVol = "C:\\Users\\avidil\\Downloads\\PlanDeVol.txt";

            int compteur = 0;

            int distance = 20;
            int degres = 45;
            int distanceParcourue = 0;

            String SaisieClavier = "1";
            //-----[ Initialisation ]-----\\
            Tello drone = new Tello(ipAddress); //Connection du Tello
            Protocole programTello = new Protocole(drone);
            TelloVideo telloVideo = new TelloVideo(drone);
            TelloPlanDeVol planDeVol = new TelloPlanDeVol();
            mouvementDuDrone mouvementDuDrone = new mouvementDuDrone(drone);

            Console.WriteLine("Lancement du " + DateTime.Now.ToString() + " session.");
            //-----[ MENU DE VOL ]-----\\
            while (compteur < 10)
            {
                // execution du projet
                Console.WriteLine("1 -> Déplacement manuel");
                Console.WriteLine("2 -> Plan de vol");
                Console.WriteLine("0 -> Quitter");

                SaisieClavier = Console.ReadLine();
                switch (SaisieClavier)
                {
                    //DEPLACEMENT MANUEL
                    case "1":
                        Console.WriteLine("///--------[ DEPLACEMENT MANUEL ]--------\\\\\\");
                        Console.WriteLine("     TOUCHE     |   COMMANDES");
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("         0      |    Arrête le drone et quitte le vol manuel");
                        Console.WriteLine("         ²      |    Démarre le drone ");
                        Console.WriteLine("         &      |    Augmente la distance à parcourir de 10");
                        Console.WriteLine("         é      |    Diminue la distance à parcourir de 10");
                        Console.ForegroundColor = ConsoleColor.White;

                        Console.WriteLine("         Z      |    Avancer");
                        Console.WriteLine("         S      |    Reculer");
                        Console.WriteLine("         Q      |    Gauche");
                        Console.WriteLine("         D      |    Droite");
                        Console.WriteLine("         A      |    Monter");
                        Console.WriteLine("         E      |    Descendre");
                        Console.WriteLine("         R      |    Tourner à gauche");
                        Console.WriteLine("         T      |    Tourner à droite");

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("         1      |    Donne le temps de vol du Tello");
                        Console.WriteLine("         2      |    Donne la batterie du Tello");
                        Console.WriteLine("         3      |    Donne la hauteur en Cm");
                        Console.ForegroundColor = ConsoleColor.White;

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("         I      |    Enregistrement lancé");
                        Console.WriteLine("         P      |    Enregistrement arrêté");
                        Console.ForegroundColor = ConsoleColor.White;

                        SaisieClavier = Console.ReadLine();
                        SaisieClavier.ToLower();
                        SaisieClavier.Trim();

                        switch (SaisieClavier)
                        {
                            case "²":

                                if (programTello.distaneToGround() != 0)
                                {
                                    afficherErreur("/!\\ Impossible de démarrer le drone, il est déjà en vol /!\\");
                                    break;
                                }

                                if (programTello.checkBatterieFaible())
                                {
                                    afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                    afficherWarning(">>>atterissage d'urgence en cours...");
                                    Console.ReadLine();


                                    break;
                                }

                                if (drone.TakeOff() == Tello.Response.OK)
                                {
                                    Console.WriteLine(">>>Décollage effectué");
                                    Console.ReadLine();
                                }
                                break; //démarrer

                            case "&":
                                if (programTello.checkBatterieFaible())
                                {
                                    afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                    afficherWarning(">>>atterissage d'urgence en cours...");
                                    Console.ReadLine();

                                    break;
                                }
                                distance = mouvementDuDrone.AugmenterLaDistance(distance);

                                break; //Augmenter la distance
                            case "é":
                                if (programTello.checkBatterieFaible())
                                {
                                    afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                    afficherWarning(">>>atterissage d'urgence en cours...");
                                    Console.ReadLine();


                                    break;
                                }
                                distance = mouvementDuDrone.DiminuerLaDistance(distance);

                                break; //Diminuer la distance

                            case "z":
                                if (programTello.checkBatterieFaible())
                                {
                                    afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                    afficherWarning(">>>atterissage d'urgence en cours...");
                                    Console.ReadLine();


                                    break;
                                }
                                mouvementDuDrone.MouvementAvant(distance);

                                break; //Avancer
                            case "s":
                                if (programTello.checkBatterieFaible())
                                {
                                    distanceParcourue = distanceParcourue + distance;
                                    afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                    afficherWarning(">>>atterissage d'urgence en cours...");
                                    Console.ReadLine();


                                    break;
                                }
                                mouvementDuDrone.MouvementArriere(distance);


                                break; //Reculer
                            case "q":
                                if (programTello.checkBatterieFaible())
                                {
                                    afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                    afficherWarning(">>>atterissage d'urgence en cours...");
                                    Console.ReadLine();
                                    distanceParcourue = distanceParcourue + distance;

                                    break;
                                }
                                mouvementDuDrone.MouvementGauche(distance);


                                break; //Aller à gauche
                            case "d":
                                if (programTello.checkBatterieFaible())
                                {
                                    afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                    afficherWarning(">>>atterissage d'urgence en cours...");
                                    Console.ReadLine();
                                    distanceParcourue = distanceParcourue + distance;

                                    break;
                                }
                                mouvementDuDrone.MouvementDroite(distance);

                                break; //Aller à droite
                            case "a":
                                if (programTello.checkBatterieFaible())
                                {
                                    afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                    afficherWarning(">>>atterissage d'urgence en cours...");
                                    Console.ReadLine();
                                    distanceParcourue = distanceParcourue + distance;
                                    break;
                                }
                                mouvementDuDrone.MouvementHaut(distance);


                                break; //Monter
                            case "e":
                                if (programTello.checkBatterieFaible())
                                {
                                    afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                    afficherWarning(">>>atterissage d'urgence en cours...");
                                    Console.ReadLine();

                                    break;
                                }
                                mouvementDuDrone.MouvementBas(distance);


                                break; //Descendre
                            case "r":
                                if (programTello.checkBatterieFaible())
                                {
                                    afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                    afficherWarning(">>>atterissage d'urgence en cours...");
                                    Console.ReadLine();


                                    break;
                                }
                                mouvementDuDrone.RotationGauche(degres);


                                break; //Tourner à gauche
                            case "t":
                                if (programTello.checkBatterieFaible())
                                {
                                    afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                    afficherWarning(">>>atterissage d'urgence en cours...");
                                    Console.ReadLine();


                                    break;
                                }
                                mouvementDuDrone.RotationDroite(degres);

                                break; //Tourner à droite

                            case "1":
                                if (programTello.checkBatterieFaible())
                                {
                                    afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                    afficherWarning(">>>atterissage d'urgence en cours...");
                                    Console.ReadLine();

                                    break;
                                }
                                Console.WriteLine(programTello.flyOfTime() + " secondes");
                                break; //Temps de vol du Tello
                            case "2":
                                Console.WriteLine(drone.Battery() + "% restant");
                                break; //Batterie du Tello
                            case "3":
                                Console.WriteLine(programTello.distaneToGround() + " cm");
                                if (programTello.checkBatterieFaible())
                                {
                                    afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                    afficherWarning(">>>atterissage d'urgence en cours...");
                                    Console.ReadLine();


                                    break;
                                }
                                break; //Distance par rapport au sol

                            case "i":
                                if (programTello.checkBatterieFaible())
                                {
                                    afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                    afficherWarning(">>>atterissage d'urgence en cours...");
                                    Console.ReadLine();


                                    break;
                                }

                                if (telloVideo.fluxVideoOn())
                                {
                                    afficherInfo("Flux vidéo démarré");
                                    Console.ReadLine();
                                }
                                else
                                {
                                    afficherErreur("/!\\ Impossible de démarrer le flux vidéo /!\\");
                                }
                                break; //Stream lancé
                            case "p":
                                if (telloVideo.fluxVideoOff())
                                {
                                    afficherInfo("Flux vidéo arrêté");
                                    Console.ReadLine();
                                }
                                else
                                {
                                    afficherErreur("/!\\ Impossible d'arrêter le flux vidéo /!\\");
                                }

                                if (programTello.checkBatterieFaible())
                                {
                                    afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                    afficherWarning(">>>atterissage d'urgence en cours...");
                                    Console.ReadLine();


                                    break;
                                }
                                break; //Stream stoppé

                            case "0":
                                drone.TakeOff();
                                SaisieClavier = "1";
                                break; //Quitter vol manuel
                        }
                        break;

                    //PLAN DE VOL
                    case "2":
                        Console.WriteLine("///--------[ PLAN DE VOl ]--------\\\\\\");
                        Console.WriteLine("     Syntaxe     ");

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("ATTENTION -> Ne pas mettre l'unité, automatiquement en Cm");
                        Console.WriteLine("ATTENTION -> Majuscule et minuscule ne dérange pas");
                        Console.WriteLine("ATTENTION -> La distance doit être un chiffre entre 20 et 500");
                        Console.ForegroundColor = ConsoleColor.White;

                        Console.WriteLine("     Avancer (distance)");
                        Console.WriteLine("     Reculer (distance)");
                        Console.WriteLine("     Gauche  (distance) -> Vas à gauche");
                        Console.WriteLine("     Droite  (distance) -> Vas à droite");

                        Console.WriteLine("     Monter  (distance)");
                        Console.WriteLine("     Descendre (distance)");

                        Console.WriteLine("     Tourner (degrès positif) -> Tourne à droite");
                        Console.WriteLine("     Tourner (degrès négatif) -> Tourne à gauche");

                        Console.WriteLine("     Repeter (nombre de fois) (mouvement) -> Répétition un certain nombre de fois tout les mouvement noté après");
                        Console.WriteLine("     Repeter (mouvement) si (condition) (signe) (limite) -> Répétition avec une condition(batterie,hauteur,temp de vol, distance parcouru) un signe (>,=,<), et une limite par exemple batterie > 50");
                       
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("   Condition -> batterie,hauteur,temp de vol, distance parcouru ");
                        Console.WriteLine("   Signe -> >,=,< ");
                        Console.WriteLine("   Limite -> Chiffre de 0 à 100");
                        Console.ForegroundColor = ConsoleColor.White;

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Veuillez écrire le chemin d'accès de votre plan de vol: ");

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("/!\\ Lorsque vous lancé le plan de vol il ne pourras pas être arrêté");
                        Console.ForegroundColor = ConsoleColor.White;

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("   0 -> Quitter le plan de vol ");
                        Console.ForegroundColor = ConsoleColor.White;

                        SaisieClavier = Console.ReadLine();
                        cheminFichierPlanDeVol = SaisieClavier;

                        if (SaisieClavier != "0")
                        {
                            SaisieClavier = Console.ReadLine();
                            SaisieClavier.ToLower();
                            SaisieClavier.Trim();
                            planDeVol.nombreDeLigne(cheminFichierPlanDeVol); //Nombre d'instruction -> Pour barre de progression
                            planDeVol.ExecutionDuFichier(planDeVol.lectureFichier(cheminFichierPlanDeVol), drone);
                        }
                        else
                        {
                            break;
                        }
                            break;

                    //QUITTER
                    case "0":
                        compteur = 11;
                        break;
                    
                }
            }
        }
        //-------------------------------------------------------------------------------------------------------------------------------------------------\\
        //-----------------------------------------------------[ MISE EN FORME AFFICHAGE CONSOLE ]---------------------------------------------------------\\
        //-------------------------------------------------------------------------------------------------------------------------------------------------\\


        // mise en forme des erreurs console
        public static void afficherErreur(String text)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Erreur --  " + text);
            Console.ForegroundColor = ConsoleColor.White;
        }

        // mise en forme des warnings console
        public static void afficherWarning(String text)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Warning -- " + text);
            Console.ForegroundColor = ConsoleColor.White;
        }

        // mise en forme des infos console
        public static void afficherInfo(String text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Info -- " + text);
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}

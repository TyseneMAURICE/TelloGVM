using System.Net;
using System.Text;
using TelloLibrary;
using ProgramTello;
using System.Security.Cryptography.X509Certificates;

namespace TelloConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //-----[ VARIABLES ]-----\\
            String ipAddress = "192.168.10.1";
            String cheminFichierPlanDeVol = "C:\\Users\\avidil\\Downloads\\PlanDeVol.txt";

            String[] historiqueDeVol;
            int compteur = 0;

            int distance = 20;
            int degres = 45;

            String saisiClavier = "";

            bool quitter = true;
            bool quitter2 = true;

            //-----[ Initialisation ]-----\\
            Tello drone = new Tello(ipAddress); //Connection du Tello
            Protocole programTello = new Protocole(drone);
            TelloVideo telloVideo = new TelloVideo(drone);
            mouvementDuDrone mouvementDuDrone = new mouvementDuDrone( drone );

            Console.WriteLine("Preparation " + DateTime.Now.ToString() + " session.");
            Console.WriteLine("Initialize OpenCV.....");
            //-----[ MENU DE VOL ]-----\\

            afficherWarning(">>>" + drone.Battery() + "% de batterie restant"); //% de batterie

            // if (drone.TakeOff() == Tello.Response.OK)
            //{
            //    Console.WriteLine(">>>Décollage effectué");
            //} //démarrage du drone
            // Console.WriteLine(">>>Decollage reussis"); // démarrage message de réussite

            //TelloBuildFly.nombreDeLigne(cheminFichierPlanDeVol); //Nombre d'instruction -> Pour barre de progression
            //TelloBuildFly.FiltrerFichier(TelloBuildFly.lectureFichier(cheminFichierPlanDeVol), drone); // execution du projet

            while (quitter = !false)
            {
                quitter2 = true;
                Console.WriteLine("1-> Planification de vol");
                Console.WriteLine("2-> Vol manuel");
                Console.WriteLine("3-> Quitter programme");
                saisiClavier = Console.ReadLine();

                switch (saisiClavier)
                {
                    case "1":
                        Console.WriteLine("1-> Choisir un fichier");
                        Console.WriteLine("2-> Crée un fichier");
                        Console.WriteLine("3-> Quitter");
                        Console.WriteLine("Ecrire votre choix: ");

                        saisiClavier = Console.ReadLine();
                        switch (saisiClavier)
                        {
                            case "1":
                                Console.WriteLine("Choisir votre fichier: ");
                                Console.WriteLine("1-Programme de vol 1");
                                Console.WriteLine("2-Programme de vol 2");
                                break;

                            case "2":

                                break;

                        }

                        break;
                    case "2":
                        Console.WriteLine("²=démarrer, &= augmenter la distance de 10, é=baisser la distance de 10, Z = Avancer , S = reculer , Q.= gauche, D = droite, A = Monter, E = Descendre, 8=tourner à gauche, 2=tourner à droite");
                        Console.WriteLine("3-> Quitter");
                        while (quitter2 = !false)
                        {

                            saisiClavier = Console.ReadLine();

                            switch (saisiClavier)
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

                                        if (programTello.atterissageUrgence())
                                        {
                                            afficherInfo(">>>Atterissage effectué");
                                        }
                                        else
                                        {
                                            afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                                        }
                                        break;
                                    }

                                    if (drone.TakeOff() == Tello.Response.OK)
                                    {
                                        Console.WriteLine(">>>Décollage effectué");
                                        Console.ReadLine();}
                                    break; //démarrer

                                case "&":
                                    if (programTello.checkBatterieFaible())
                                    {
                                        afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                        afficherWarning(">>>atterissage d'urgence en cours...");
                                        Console.ReadLine();

                                        if (programTello.atterissageUrgence())
                                        {
                                            afficherInfo(">>>Atterissage effectué");
                                        }
                                        else
                                        {
                                            afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                                        }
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

                                        if (programTello.atterissageUrgence())
                                        {
                                            afficherInfo(">>>Atterissage effectué");
                                        }
                                        else
                                        {
                                            afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                                        }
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

                                        if (programTello.atterissageUrgence())
                                        {
                                            afficherInfo(">>>Atterissage effectué");
                                        }
                                        else
                                        {
                                            afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                                        }
                                        break;
                                    }
                                    mouvementDuDrone.MouvementAvant(distance);

                                    break; //Avancer
                                case "s":
                                    if (programTello.checkBatterieFaible())
                                    {
                                        afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                        afficherWarning(">>>atterissage d'urgence en cours...");
                                        Console.ReadLine();

                                        if (programTello.atterissageUrgence())
                                        {
                                            afficherInfo(">>>Atterissage effectué");
                                        }
                                        else
                                        {
                                            afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                                        }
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

                                        if (programTello.atterissageUrgence())
                                        {
                                            afficherInfo(">>>Atterissage effectué");
                                        }
                                        else
                                        {
                                            afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                                        }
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

                                        if (programTello.atterissageUrgence())
                                        {
                                            afficherInfo(">>>Atterissage effectué");
                                        }
                                        else
                                        {
                                            afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                                        }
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

                                        if (programTello.atterissageUrgence())
                                        {
                                            afficherInfo(">>>Atterissage effectué");
                                        }
                                        else
                                        {
                                            afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                                        }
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

                                        if (programTello.atterissageUrgence())
                                        {
                                            afficherInfo(">>>Atterissage effectué");
                                        }
                                        else
                                        {
                                            afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                                        }
                                        break;
                                    }
                                    mouvementDuDrone.MouvementBas(distance);


                                    break; //Descendre
                                case "8":
                                    if (programTello.checkBatterieFaible())
                                    {
                                        afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                        afficherWarning(">>>atterissage d'urgence en cours...");
                                        Console.ReadLine();

                                        if (programTello.atterissageUrgence())
                                        {
                                            afficherInfo(">>>Atterissage effectué");
                                        }
                                        else
                                        {
                                            afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                                        }
                                        break;
                                    }
                                    mouvementDuDrone.RotationGauche(degres);


                                    break; //Tourner à gauche
                                case "2":
                                    if (programTello.checkBatterieFaible())
                                    {
                                        afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                        afficherWarning(">>>atterissage d'urgence en cours...");
                                        Console.ReadLine();

                                        if (programTello.atterissageUrgence())
                                        {
                                            afficherInfo(">>>Atterissage effectué");
                                        }
                                        else
                                        {
                                            afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                                        }
                                        break;
                                    }
                                    mouvementDuDrone.RotationDroite(degres);

                                    break; //Tourner à droite

                                case "7":
                                    if (programTello.checkBatterieFaible())
                                    {
                                        afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                        afficherWarning(">>>atterissage d'urgence en cours...");
                                        Console.ReadLine();

                                        if (programTello.atterissageUrgence())
                                        {
                                            afficherInfo(">>>Atterissage effectué");
                                        }
                                        else
                                        {
                                            afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                                        }
                                        break;
                                    }
                                    Console.WriteLine(programTello.flyOfTime() + " secondes");
                                      break; //Temps de vol du Tello
                                case "0":
                                    Console.WriteLine(drone.Battery() + "% restant");
                                      break; //Batterie du Tello
                                case "9":
                                    Console.WriteLine(programTello.distaneToGround() + " cm");
                                    if (programTello.checkBatterieFaible())
                                    {
                                        afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                        afficherWarning(">>>atterissage d'urgence en cours...");
                                        Console.ReadLine();

                                        if (programTello.atterissageUrgence())
                                        {
                                            afficherInfo(">>>Atterissage effectué");
                                        }
                                        else
                                        {
                                            afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                                        }
                                        break;
                                    }
                                    break; //Distance par rapport au sol
                                case "o":
                                    if (programTello.checkBatterieFaible())
                                    {
                                        afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                                        afficherWarning(">>>atterissage d'urgence en cours...");
                                        Console.ReadLine();

                                        if (programTello.atterissageUrgence())
                                        {
                                            afficherInfo(">>>Atterissage effectué");                     
                                        }
                                        else
                                        {
                                            afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                                        }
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

                                        if (programTello.atterissageUrgence())
                                        {
                                            afficherInfo(">>>Atterissage effectué");
                                        }
                                        else
                                        {
                                            afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                                        }
                                        break;
                                    }
                                    break; //Stream stoppé

                                case "3":
                                    quitter2 = false;
                                    break; //Quitter vol manuel
                            }
                        }
                        break;
                    case "3":
                        quitter = false;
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

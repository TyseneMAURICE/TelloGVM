using System.Net;
using System.Text;
using TelloLibrary;
using ProgramTello;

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
            ProgrammeTello programTello = new ProgrammeTello();
            TelloVideo telloVideo = new TelloVideo();
            TelloVol telloVol = new TelloVol();

            Console.WriteLine("Preparation " + DateTime.Now.ToString() + " session.");
            Console.WriteLine("Initialize OpenCV.....");
            //-----[ MENU DE VOL ]-----\\

            programTello.afficherWarning(">>>" + drone.Battery() + "% de batterie restant"); //% de batterie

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

                                    if ((programTello.distaneToGround(drone) != 0) && (programTello.checkBatterieFaible(drone)))
                                    {
                                        programTello.afficherErreur("/!\\ Impossible de démarrer le drone, il est déjà en vol /!\\");
                                        break;
                                    }

                                    if (drone.TakeOff() == Tello.Response.OK)
                                    {
                                        Console.WriteLine(">>>Décollage effectué");
                                        Console.ReadLine();
                                    }
                                    historiqueDeVol[compteur] = "decollage";
                                    compteur++;

                                    break; //démarrer

                                case "&":
                                    if (programTello.checkBatterieFaible(drone))
                                    {
                                        break;
                                    }
                                    distance = TelloVol.AugmenterLaDistance(distance);
                                    historiqueDeVol[compteur] = " " + distance;
                                    compteur++;

                                    break; //Augmenter la distance
                                case "é":
                                    if (programTello.checkBatterieFaible(drone))
                                    {
                                        break;
                                    }
                                    distance = TelloVol.DiminuerLaDistance(distance);
                                    historiqueDeVol[compteur] = " " + distance;
                                    compteur++;
                                    break; //Diminuer la distance
                                case "z":
                                    if (programTello.checkBatterieFaible(drone))
                                    {
                                        break;
                                    }
                                    TelloVol.MouvementAvant(distance, drone);
                                    historiqueDeVol[compteur] = "avancer";
                                    compteur++;

                                    break; //Avancer
                                case "s":
                                    if (programTello.checkBatterieFaible(drone))
                                    {
                                        break;
                                    }
                                    TelloVol.MouvementArriere(distance, drone);
                                    historiqueDeVol[compteur] = "reculer";
                                    compteur++;

                                    break; //Reculer
                                case "q":
                                    if (programTello.checkBatterieFaible(drone))
                                    {
                                        break;
                                    }
                                    TelloVol.MouvementGauche(distance, drone);
                                    historiqueDeVol[compteur] = "gauche";
                                    compteur++;

                                    break; //Aller à gauche
                                case "d":
                                    if (programTello.checkBatterieFaible(drone))
                                    {
                                        break;
                                    }
                                    TelloVol.MouvementDroite(distance, drone);
                                    historiqueDeVol[compteur] = "droite";
                                    compteur++;

                                    break; //Aller à droite
                                case "a":
                                    if (programTello.checkBatterieFaible(drone))
                                    {
                                        break;
                                    }
                                    TelloVol.MouvementHaut(distance, drone);
                                    historiqueDeVol[compteur] = "monter";
                                    compteur++;

                                    break; //Monter
                                case "e":
                                    if (programTello.checkBatterieFaible(drone))
                                    {
                                        break;
                                    }
                                    TelloVol.MouvementBas(distance, drone);
                                    historiqueDeVol[compteur] = "descendre";
                                    compteur++;

                                    break; //Descendre
                                case "8":
                                    if (programTello.checkBatterieFaible(drone))
                                    {
                                        break;
                                    }
                                    TelloVol.RotationGauche(degres, drone);
                                    historiqueDeVol[compteur] = "TournerG";
                                    compteur++;

                                    break; //Tourner à gauche
                                case "2":
                                    if (programTello.checkBatterieFaible(drone))
                                    {
                                        break;
                                    }
                                    TelloVol.RotationDroite(degres, drone);
                                    historiqueDeVol[compteur] = "Tourner";
                                    compteur++;

                                    break; //Tourner à droite

                                case "7":
                                    Console.WriteLine(programTello.flyOfTime(drone) + " secondes");
                                    if (programTello.checkBatterieFaible(drone))
                                    {
                                        break;
                                    }
                                    break;
                                case "o":
                                      telloVideo.fluxVideoOn(drone);
                                      break;
                                case "p":
                                      telloVideo.fluxVideoOff(drone);
                                      break;
                                      break; //Temp de vol
                                case "0":
                                      Console.WriteLine(drone.Battery() + "% restant");
                                      break; //Batterie du Tello
                                case "9":
                                    Console.WriteLine(programTello.distaneToGround(drone) + " cm");
                                    programTello.checkBatterieFaible(drone);
                                    break; //Distance par rapport au sol
                                case "o":
                                    telloVideo.fluxVideoOn(drone);
                                    break; //Stream lancé
                                case "p":
                                    telloVideo.fluxVideoOff(drone);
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
    }
}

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
            String SaisiClavier1 = "";
            String ipAddress = "192.168.10.1";
            String cheminFichierPlanDeVol = "C:\\Users\\avidil\\Downloads\\PlanDeVol.txt";
            int distance = 20;
            int degres = 45;

            //-----[ Initialisation ]-----\\
            Tello drone = new Tello(ipAddress); //Connection du Tello
            ProgrammeTello programTello = new ProgrammeTello();
            TelloVideo telloVideo = new TelloVideo();

            //-----[ MENU DE VOL ]-----\\
            Console.WriteLine("Preparation " + DateTime.Now.ToString() + " session.");
            Console.WriteLine("Initialize OpenCV.....");

            Console.WriteLine(drone.Battery() + "% de batterie restant");

            if (drone.TakeOff() == Tello.Response.OK)
            {
                Console.WriteLine("Décollage effectué");
            }
            Console.WriteLine("Decollage reussis");
            TelloBuildFly.nombreDeLigne(cheminFichierPlanDeVol); //Nombre d'instruction -> Pour barre de progression
            //TelloBuildFly.FiltrerFichier(TelloBuildFly.lectureFichier(cheminFichierPlanDeVol), drone);
            /*Console.WriteLine("²=démarrer, 5=Programme de vol 'autre salle' &= augmenter la distance de 10, é=baisser la distance de 10, Z = Avancer , S = reculer , Q.= gauche, D = droite, A = Monter, E = Descendre, 8=tourner à gauche, 2=tourner à droite, 5=niveau batterie");


            while (true)
            {
                SaisiClavier1 = "9";
                SaisiClavier1 = Console.ReadLine();

                switch (SaisiClavier1)
                {
                    case "²":

                        if ((programTello.distaneToGround(drone) != 0) && (programTello.checkBatterieFaible(drone)))
                        {
                            Console.WriteLine("Le drone est déjà en vol");
                            break;
                        }

                        if (drone.TakeOff() == Tello.Response.OK)
                        {
                            Console.WriteLine("Décollage effectué");
                            Console.ReadLine();
                        }

                        break;

                    case "&":
                        if (programTello.checkBatterieFaible(drone))
                        {
                            break;
                        }
                        TelloVol.AugmenterLaDistance(distance);
                       
                        break;

                    case "é":
                        if (programTello.checkBatterieFaible(drone))
                        {
                            break;
                        }
                        TelloVol.DiminuerLaDistance(distance);
                        break;

                    case "z":
                        if (programTello.checkBatterieFaible(drone))
                        {
                            break;
                        }
                        TelloVol.MouvementAvant(distance, drone);
                        break;
                    case "s":
                        if (programTello.checkBatterieFaible(drone))
                        {
                            break;
                        }
                        TelloVol.MouvementArriere(distance, drone);
                        break;

                    case "q":
                        if (programTello.checkBatterieFaible(drone))
                        {
                            break;
                        }
                        TelloVol.MouvementGauche(distance, drone);
                        break;

                    case "d":
                        if (programTello.checkBatterieFaible(drone))
                        {
                            break;
                        }
                        TelloVol.MouvementDroite(distance, drone);
                        break;

                    case "a":
                        if (programTello.checkBatterieFaible(drone))
                        {
                            break;
                        }
                        TelloVol.MouvementHaut(distance, drone);
                        break;

                    case "e":
                        if (programTello.checkBatterieFaible(drone))
                        {
                            break;
                        }
                        TelloVol.MouvementBas(distance, drone);
                        break;

                    case "8":
                        if (programTello.checkBatterieFaible(drone))
                        {
                            break;
                        }
                        TelloVol.RotationGauche(degres, drone);
                        break;

                    case "2":
                        if (programTello.checkBatterieFaible(drone))
                        {
                            break;
                        }
                        TelloVol.RotationDroite(degres, drone);
                     break;

                    case "5":
                        TelloVol.MouvementAvant(500, drone);
                        TelloVol.RotationDroite(degres, drone);
                        TelloVol.MouvementAvant(200,drone);

                        break;
                    case "7":
                        Console.WriteLine(programTello.flyOfTime(drone) + " secondes");
                        if (programTello.checkBatterieFaible(drone))
                        {
                            break;
                        }
                        break;

                    case "0":
                        Console.WriteLine(drone.Battery() + "% restant");
                        break;

                    case "9":
                        Console.WriteLine(programTello.distaneToGround(drone) + " cm");
                        programTello.checkBatterieFaible(drone);
                        break;
                    case "o":
                        telloVideo.fluxVideoOn(drone);
                        break;
                    case "p":
                        telloVideo.fluxVideoOff(drone);
                        break;

                }

                }*/
        }
    }
    }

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
            String SaisiClavier1 = " ";
            String ipAddress = "192.168.10.1";
            int distance = 20;
            int degres = 45;


            //-----[ Initialisation ]-----\\
            Tello drone = new Tello(ipAddress);
            TelloConsole.TelloVol CommandeDeVol;
            TelloLibrary.MoveAction moveAction;
            ProgrammeTello programTello = new ProgrammeTello();

            //-----[ MENU DE VOL ]-----\\
            Console.WriteLine("Z = Avancer , S = reculer , Q.= gauche, D = droite, A = Tourner à gauche, E = Tourner à droite");
            SaisiClavier1 = Console.ReadLine();
            while (true)
            {
                switch (SaisiClavier1)
                {
                    case "z":
                        TelloVol.MouvementAvant(distance, drone);

                        break;
                    case "s":
                        TelloVol.MouvementArriere(distance, drone);
                        break;

                    case "q":
                        TelloVol.MouvementGauche(distance, drone);
                        break;

                    case "d":
                        TelloVol.MouvementDroite(distance, drone);
                        break;

                    case "a":
                        TelloVol.RotationGauche(degres, drone);
                        break;

                    case "e":
                        TelloVol.RotationDroite(degres, drone);
                        break;

                }
            }

                while (true)
                {
                    switch (menu)
                    {
                        case 1:
                            if (programTello.checkBatterieFaible())
                            {
                                break;
                            }
                            break;
                        case 2:
                            if (programTello.checkBatterieFaible())
                            {
                                break;
                            }
                            break;
                        case 3:
                            if (programTello.checkBatterieFaible())
                            {
                                break;
                            }
                            break;
                        case 4:
                            if (programTello.checkBatterieFaible())
                            {
                                break;
                            }
                            break;
                        case 5:
                            if (programTello.checkBatterieFaible())
                            {
                                break;
                            }
                            break;
                        case 6:
                            if (programTello.checkBatterieFaible())
                            {
                                break;
                            }
                            break;
                        case 7:
                            if (programTello.checkBatterieFaible())
                            {
                                break;
                            }
                            break;
                        case 8:
                            if (programTello.checkBatterieFaible())
                            {
                                break;
                            }
                            break;
                        case 9:
                            Console.WriteLine(drone.Battery() + "% de batterie restant");
                            if (programTello.checkBatterieFaible())
                            {
                                break;
                            }
                            break;
                            //case 10:
                            //    if (programTello.checkBatterieFaible())
                            //    {
                            //        break;
                            //    }
                            //    programTello.fluxVideoOn();
                            //    break;
                            //case 11:
                            //    if (programTello.checkBatterieFaible())
                            //    {
                            //        break;
                            //    }
                            //    programTello.fluxVideoOff();
                            //    break;
                    }
                }
            }
        }
    }

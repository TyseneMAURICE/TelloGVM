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
            int distance = 20;
            int degres = 45;

            //-----[ Initialisation ]-----\\
            Tello drone = new Tello(ipAddress); //Connection du Tello
            ProgrammeTello programTello = new ProgrammeTello();

            //-----[ MENU DE VOL ]-----\\
            
            
           
            while (true)
            {
                SaisiClavier1 = "9";
                Console.WriteLine(drone.Battery() + "% de batterie restant");
                Console.WriteLine("²=démarrer, 5=Programme de vol 'autre salle' &= augmenter la distance de 10, é=baisser la distance de 10, Z = Avancer , S = reculer , Q.= gauche, D = droite, A = Monter, E = Descendre, 8=tourner à gauche, 2=tourner à droite, 5=niveau batterie");
                SaisiClavier1 = Console.ReadLine();

                switch (SaisiClavier1)
                {
                    case "²":
                        drone.TakeOff();
                        break;

                    case "&":

                            TelloVol.AugmenterLaDistance(distance);
                       
                        break;

                    case "é":
                        TelloVol.DiminuerLaDistance(distance);
                        break;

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
                     
                        TelloVol.MouvementHaut(distance, drone);
                        break;

                    case "e":
                       
                        TelloVol.MouvementBas(distance, drone);

                        break;

                    case "8":
                    
                        TelloVol.RotationGauche(degres, drone);
                        break;

                    case "2":
                 
                     TelloVol.RotationDroite(degres, drone);
                     break;

                    case "5":
                        TelloVol.MouvementAvant(500, drone);
                        TelloVol.RotationDroite(degres, drone);
                        TelloVol.MouvementAvant(200,drone);

                        //Console.WriteLine(drone.Battery() + "% de batterie restant");
                        // if (programTello.checkBatterieFaible())
                        //{
                        //   break;
                        //}

                        break;
                    case "7":
                        Console.WriteLine(programTello.flyOfTime(drone) + " secondes");
                        break;

                    case "9":
                        Console.WriteLine(programTello.distaneToGround(drone) + " cm");
                        break;

                }

                }
            }
        }
    }

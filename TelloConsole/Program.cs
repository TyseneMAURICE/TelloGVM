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
            String ipAddress = "192.168.10.1";
            Tello drone = new Tello(ipAddress);

            ProgrammeTello programTello = new ProgrammeTello();

            // connection au Tello
            programTello.connectionTello(ipAddress);

            

            Console.WriteLine("1 = Avancer , 2 = reculer , 3.= gauche, 4 = droite, 5 = roulis à gauche, 6 = roulis à droite, 7 = monter, 8 = descendre, 9 = pourcentage batterie, 10 = Start Vidéo, 11 = Stop vidéo");
            String SaisiClavier = Console.ReadLine();
            int menu = Convert.ToInt32(SaisiClavier);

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

using System.Net;
using System.Text;
using TelloLibrary;

namespace TelloConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String ipAddress = "192.168.10.1";
            Tello drone = new Tello(ipAddress);

            Console.WriteLine("oui");
            TelloConsole.TelloVol CommandeDeVol;
            TelloLibrary.MoveAction moveAction;

            Console.WriteLine("1 = Avancer , 2 = reculer , 3.= gauche, 4 = droite, 5 = haut, 6 = descendre");
            String SaisiClavier = Console.ReadLine();
            int choix = Convert.ToInt32(SaisiClavier);

            while (true)
            {
                switch (choix)
                {
                    case 1:
                        drone.MoveForward(10);
                        break;
                    case 2:
                        break;
                    case 3:

                        break;
                    case 4:

                        break;
                    case 5:
                        drone.MoveUp(10);
                        break;
                    case 6:

                        break;

                }
            }

        }


    }
}

using TelloLibrary;

namespace ProgramTello
{
    public class ProgrammeTello
    {

        // fait atterir le drone si la batterie est inférieure à 10%
        public bool checkBatterieFaible(Tello drone)
        {

            int batterie = int.Parse(drone.Battery());

            if ((batterie < 10) && (distaneToGround(drone) != 0))

            {
                Console.WriteLine("Batterie faible : " + drone.Battery() + "% restant");
                Console.WriteLine("atterissage d'urgence en cours...");
                Console.ReadLine();

                if (drone.Land() == Tello.Response.OK)
                {
                    Console.WriteLine("Atterissage effectué");
                } else
                {
                    Console.WriteLine(" /!\\ problème lors de la tentative d'atterissage /!\\");
                }
                return true;
            }

            return false;
        }


        // recupére le temp de vol du drone
        public int flyOfTime(Tello drone)
        {
            int flyTime = drone.State.time;
            return flyTime;
        }

        // recupére la distance du drone par rapport au sol en cm
        public int distaneToGround(Tello drone)
        {
            int distance = drone.State.height;
            return distance;
        }


        //----------------------------//
        //----------------------------//
        //----------------------------//

        // démarre le flux vidéo du drone
        public void fluxVideoOn(Tello drone)
        {
            if (drone.StreamOn() == Tello.Response.OK);
            Console.WriteLine("Flux vidéo démarré");
            Console.ReadLine();
        }

        // arrete le flux vidéo du drone
        public void fluxVideoOff(Tello drone)
        {
            if (drone.StreamOff() == Tello.Response.OK) ;
            Console.WriteLine("Flux vidéo arrêté");
            Console.ReadLine();
        }



    }
}

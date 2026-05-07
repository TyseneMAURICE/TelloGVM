using TelloLibrary;

namespace ProgramTello
{
    public class ProgrammeTello
    {


        //---------[ Protocole ]---------\\
        public bool checkBatterieFaible(Tello drone)
        {

            int batterie = int.Parse(drone.Battery());

            if ((batterie < 10) && (distaneToGround(drone) != 0))

            {
                Console.WriteLine(">>>Batterie faible : " + drone.Battery() + "% restant");
                Console.WriteLine(">>>atterissage d'urgence en cours...");
                Console.ReadLine();

                if (drone.Land() == Tello.Response.OK)
                {
                    Console.WriteLine(">>>Atterissage effectué");
                }
                else
                {
                    Console.WriteLine(" /!\\ problème lors de la tentative d'atterissage /!\\");
                }
                return true;
            }

            return false;
        } // fait atterir le drone si la batterie est inférieure à 10%
        public void rembobiner(string[] CommandeUtilisateur)
        {
        } //Reviens au point de départ du Tello

        //---------[ Historique ]---------\\
        public void ecrireHistoriqueVol(String operationDuTello) 
        {
        } //Ecriture de l'historique du vol
        public void lectureHistoriqueVol(String[] historiqueDeVol) 
        {
        } //Lecture de l'historique du vol

        //---------[ Stats ]---------\\
        public int flyOfTime(Tello drone)
        {
            int flyTime = drone.State.time;
            return flyTime;
        }   // recupére le temp de vol du drone
        public int distaneToGround(Tello drone)
        {
            int distance = drone.State.height;
            return distance;
        } // recupére la distance du drone par rapport au sol en cm

        //---------[ Erreurs/Message ]---------\\


    }
}

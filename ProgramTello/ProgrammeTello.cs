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
                afficherWarning(">>>Batterie faible : " + drone.Battery() + "% restant");
                afficherWarning(">>>atterissage d'urgence en cours...");
                Console.ReadLine();

                if (drone.Land() == Tello.Response.OK)
                {
                    afficherInfo(">>>Atterissage effectué");
                }
                else
                {
                    afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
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
        }

        //-------------------------------------------------------------------------------------------------------------------------------------------------\\
        //-----------------------------------------------------[ MISE EN FORME AFFICHAGE CONSOLE ]---------------------------------------------------------\\
        //-------------------------------------------------------------------------------------------------------------------------------------------------\\
        
        // mise en forme des erreurs console
        public void afficherErreur(String text)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Erreur --  " + text);
            Console.ForegroundColor = ConsoleColor.White;
        }

        // mise en forme des warnings console
        public void afficherWarning(String text)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Warning -- " + text);
            Console.ForegroundColor = ConsoleColor.White;
        }

        // mise en forme des infos console
        public void afficherInfo(String text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Info -- " + text);
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}

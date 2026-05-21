using System.Text;
using TelloLibrary;

namespace ProgramTello
{
    public class Protocole
    {

        private Tello _drone;

        public Protocole(Tello drone)
        {
            _drone = drone;
        }


        //---------[ Protocole ]---------\\
        public bool checkBatterieFaible()
        {
            if (!(_drone.Battery() == "FAIL"))
            {
                int batterie = int.Parse(_drone.Battery()); 
                if ((batterie < 10) && (distaneToGround() != 0))
            {
                return true;
            }
            }

           
            return false;
        } // check la batterie du drone si elle est inférieure à 10%

            //{
                //afficherWarning(">>>Batterie faible : " + _drone.Battery() + "% restant");
                //afficherWarning(">>>atterissage d'urgence en cours...");
                //Console.ReadLine();

                //if (_drone.Land() == Tello.Response.OK)
                //{
                //    afficherInfo(">>>Atterissage effectué");
                //}
                //else
                //{
                //    afficherErreur("/!\\ problème lors de la tentative d'atterissage /!\\");
                //}
                //return true;
            //}
            //return false;
        //} //Atterissage d'urgence du drone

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
        public int flyOfTime()
        {
            int flyTime = _drone.State.time;
            return flyTime;
        }   // recupére le temp de vol du drone
        public int distaneToGround()
        {
            int distance = _drone.State.height;
            return distance;
        }

        //---------[ Message ]---------\\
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

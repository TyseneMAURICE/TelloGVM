using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TelloLibrary;

namespace TelloConsole
{
    public class TelloVideo
    {

        // démarre le flux vidéo du drone
        public void fluxVideoOn(Tello drone)
        {
            drone.StreamOn();
            Console.WriteLine("Flux vidéo démarré");
            Console.ReadLine();
        }

        // arrete le flux vidéo du drone
        public void fluxVideoOff(Tello drone)
        {
            drone.StreamOff();
            Console.WriteLine("Flux vidéo arrêté");
            Console.ReadLine();
        }

    }
}

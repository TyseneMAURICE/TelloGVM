using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TelloConsole
{
    internal class TelloVideo
    {
        TelloLibrary.Tello drone;

        // démarre le flux vidéo du drone
        public void fluxVideoOn()
        {
            drone.StreamOn();
            Console.WriteLine("Flux vidéo démarré");
            Console.ReadLine();
        }

        // arrete le flux vidéo du drone
        public void fluxVideoOff()
        {
            drone.StreamOff();
            Console.WriteLine("Flux vidéo arrêté");
            Console.ReadLine();
        }

    }
}

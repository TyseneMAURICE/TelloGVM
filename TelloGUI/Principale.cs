using ProgramTello;
using TelloConsole;
namespace TelloGUI
{
    public partial class Principale : Form
    {

        TelloLibrary.Tello drone = new TelloLibrary.Tello("192.168.10.1");
        public Principale()
        {
            InitializeComponent();
        }

        ProgrammeTello telloConsole = new ProgrammeTello();

        private void Principale_Load(object sender, EventArgs e)
        {

        }

        private void FlecheHaut_Click(object sender, EventArgs e)
        {
            drone.MoveForward(20);
        }

        private void FlecheGauche_Click(object sender, EventArgs e)
        {
            drone.MoveLeft(20);
        }

        private void flecheDroite_Click(object sender, EventArgs e)
        {
            drone.MoveRight(20);
        }

        private void FlecheBas_Click(object sender, EventArgs e)
        {
            drone.MoveBackward(20);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            drone.TakeOff();
        }

        private void ConnecterTello_Click(object sender, EventArgs e)
        {
            //méthode pour connecter le tello fait par florian, pas encore implémenté
        }

        private void DeconnectTello_Click(object sender, EventArgs e)
        {
            //méthode pour déconnecter le tello fait par florian, pas encore implémenté
        }
    }
}

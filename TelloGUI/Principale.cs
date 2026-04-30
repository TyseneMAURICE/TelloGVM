using ProgramTello;
namespace TelloGUI
{
    public partial class Principale : Form
    {

        TelloLibrary.Tello drone = new TelloLibrary.Tello("192.168.10.1");
        public Principale()
        {
            InitializeComponent();
        }


        TelloVol telloV = new TelloVol();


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
        } //décoller

        private void Monter_Click(object sender, EventArgs e)
        {
            drone.MoveUp(20);
        }

        private void Descendre_Click(object sender, EventArgs e)
        {
            drone.MoveDown(20);
        }

        private void NvBatt_Click(object sender, EventArgs e)
        {
            NvBatt.Text = drone.Battery() + " %";
            if (int.Parse(drone.Battery()) < 10)
            {
                MessageBox.Show("Attention, le drone va descendre !", "Atterissage d'urgence", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }  
        } //à tester
        
    }
}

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
        ProgrammeTello programme = new ProgrammeTello();


        private void Principale_Load(object sender, EventArgs e)
        {

        }

        private void FlecheHaut_Click(object sender, EventArgs e)
        {
            drone.MoveForward(20);
            NvBatt.Text = drone.Battery() + " %";
            Tvol.Text = programme.flyOfTime(drone).ToString() + " secondes";
            if (int.Parse(drone.Battery()) < 10)
            {
                NvBatt.Text = drone.Battery() + " %";
                MessageBox.Show("Attention, le drone va descendre !", "Atterissage d'urgence", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Atterrir_Click(sender, e);
            }
        }

        private void FlecheGauche_Click(object sender, EventArgs e)
        {
            drone.MoveLeft(20);
            NvBatt.Text = drone.Battery() + " %";
            Tvol.Text = programme.flyOfTime(drone).ToString() + " secondes";
            if (int.Parse(drone.Battery()) < 10)
            {
                NvBatt.Text = drone.Battery() + " %";
                MessageBox.Show("Attention, le drone va descendre !", "Atterissage d'urgence", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Atterrir_Click(sender, e);
            }
        }

        private void flecheDroite_Click(object sender, EventArgs e)
        {
            drone.MoveRight(20);
            NvBatt.Text = drone.Battery() + " %";
            Tvol.Text = programme.flyOfTime(drone).ToString() + " secondes";
            if (int.Parse(drone.Battery()) < 10)
            {
                NvBatt.Text = drone.Battery() + " %";
                MessageBox.Show("Attention, le drone va descendre !", "Atterissage d'urgence", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Atterrir_Click(sender, e);
            }
        }

        private void FlecheBas_Click(object sender, EventArgs e)
        {
            drone.MoveBackward(20);
            NvBatt.Text = drone.Battery() + " %";
            Tvol.Text = programme.flyOfTime(drone).ToString() + " secondes";
            if (int.Parse(drone.Battery()) < 10)
            {
                NvBatt.Text = drone.Battery() + " %";
                MessageBox.Show("Attention, le drone va descendre !", "Atterissage d'urgence", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Atterrir_Click(sender, e);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            drone.TakeOff();
            NvBatt.Text = drone.Battery() + " %";
            Tvol.Text = programme.flyOfTime(drone).ToString() + " secondes";
        } //décoller

        private void Monter_Click(object sender, EventArgs e)
        {
            drone.MoveUp(20);
            NvBatt.Text = drone.Battery() + " %";
            Tvol.Text = programme.flyOfTime(drone).ToString() + " secondes";
            if (int.Parse(drone.Battery()) < 10)
            {
                NvBatt.Text = drone.Battery() + " %";
                MessageBox.Show("Attention, le drone va descendre !", "Atterissage d'urgence", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Atterrir_Click(sender, e);
            }
        }

        private void Descendre_Click(object sender, EventArgs e)
        {
            drone.MoveDown(20);
            NvBatt.Text = drone.Battery() + " %";
            Tvol.Text = programme.flyOfTime(drone).ToString() + " secondes";
            if (int.Parse(drone.Battery()) < 10)
            {
                NvBatt.Text = drone.Battery() + " %";
                MessageBox.Show("Attention, le drone va descendre !", "Atterissage d'urgence", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Atterrir_Click(sender, e);
            }
        }

        private void Atterrir_Click(object sender, EventArgs e)
        {
            drone.Land();
            Tvol.Text = programme.flyOfTime(drone).ToString() + " secondes";
        }

        private void rotationDroite_Click(object sender, EventArgs e)
        {
            drone.TurnClockwise(180);
            NvBatt.Text = drone.Battery() + " %";
            Tvol.Text = programme.flyOfTime(drone).ToString() + " secondes";
            if (int.Parse(drone.Battery()) < 10)
            {
                NvBatt.Text = drone.Battery() + " %";
                MessageBox.Show("Attention, le drone va descendre !", "Atterissage d'urgence", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Atterrir_Click(sender, e);
            }
        }

        private void rotationGauche_Click(object sender, EventArgs e)
        {
            drone.TurnCounterClockwise(180);
            NvBatt.Text = drone.Battery() + " %";
            Tvol.Text = programme.flyOfTime(drone).ToString() + " secondes";
            if (int.Parse(drone.Battery()) < 10)
            {
                NvBatt.Text = drone.Battery() + " %";
                MessageBox.Show("Attention, le drone va descendre !", "Atterissage d'urgence", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Atterrir_Click(sender, e);
            }
        }

        
       
    }
}

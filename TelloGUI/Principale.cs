using ProgramTello;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media;
using AxWMPLib;
using System.Windows.Threading;
namespace TelloGUI
{

    public partial class Principale : Form
    {

        TelloLibrary.Tello drone;
        mouvementDuDrone telloV;
        Protocole programme;
        TelloVideo telloVideo;
        TelloPlanDeVol planDeVol;
        

        public Principale()
        {
            InitializeComponent();

            drone = new TelloLibrary.Tello("192.168.10.1");
            telloV = new mouvementDuDrone(drone);
            programme = new Protocole(drone);
            telloVideo = new TelloVideo(drone);
            planDeVol = new TelloPlanDeVol();

        }




        private void Principale_Load(object sender, EventArgs e)
        {

        }

        //direction-mvt
        private void FlecheHaut_Click(object sender, EventArgs e)
        {
            drone.MoveForward(20);
            NvBatt.Text = drone.Battery() + " %";
            Tvol.Text = programme.flyOfTime().ToString() + " secondes";
            NvHauteur.Text = programme.distaneToGround().ToString() + " cm";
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
            Tvol.Text = programme.flyOfTime().ToString() + " secondes";
            NvHauteur.Text = programme.distaneToGround().ToString() + " cm";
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
            Tvol.Text = programme.flyOfTime().ToString() + " secondes";
            NvHauteur.Text = programme.distaneToGround().ToString() + " cm";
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
            Tvol.Text = programme.flyOfTime().ToString() + " secondes";
            NvHauteur.Text = programme.distaneToGround().ToString() + " cm";
            if (int.Parse(drone.Battery()) < 10)
            {
                NvBatt.Text = drone.Battery() + " %";
                MessageBox.Show("Attention, le drone va descendre !", "Atterissage d'urgence", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Atterrir_Click(sender, e);
            }
        }

        private void Monter_Click(object sender, EventArgs e)
        {
            drone.MoveUp(20);
            NvBatt.Text = drone.Battery() + " %";
            Tvol.Text = programme.flyOfTime().ToString() + " secondes";
            NvHauteur.Text = programme.distaneToGround().ToString() + " cm";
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
            Tvol.Text = programme.flyOfTime().ToString() + " secondes";
            NvHauteur.Text = programme.distaneToGround().ToString() + " cm";
            if (int.Parse(drone.Battery()) < 10)
            {
                NvBatt.Text = drone.Battery() + " %";
                MessageBox.Show("Attention, le drone va descendre !", "Atterissage d'urgence", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Atterrir_Click(sender, e);
            }
        }

        private void rotationDroite_Click(object sender, EventArgs e)
        {
            drone.TurnClockwise(180);
            NvBatt.Text = drone.Battery() + " %";
            Tvol.Text = programme.flyOfTime().ToString() + " secondes";
            NvHauteur.Text = programme.distaneToGround().ToString() + " cm";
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
            Tvol.Text = programme.flyOfTime().ToString() + " secondes";
            NvHauteur.Text = programme.distaneToGround().ToString() + " cm";
            if (int.Parse(drone.Battery()) < 10)
            {
                NvBatt.Text = drone.Battery() + " %";
                MessageBox.Show("Attention, le drone va descendre !", "Atterissage d'urgence", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Atterrir_Click(sender, e);
            }
        }

        //décollage et atterissage du drone
        private void button1_Click(object sender, EventArgs e)
        {
            drone.TakeOff();
            NvBatt.Text = drone.Battery() + " %";
            Tvol.Text = programme.flyOfTime().ToString() + " secondes";
            NvHauteur.Text = programme.distaneToGround().ToString() + " cm";
        }

        private void Atterrir_Click(object sender, EventArgs e)
        {
            drone.Land();
            Tvol.Text = programme.flyOfTime().ToString() + " secondes";
            NvHauteur.Text = programme.distaneToGround().ToString() + " cm";
        }

        //flux vidéo du drone
        private void fluxVideo_CheckedChanged(object sender, EventArgs e)
        {
            if (fluxVideo.Checked)
            {
                telloVideo.fluxVideoOn();
            }
            else
            {
                telloVideo.fluxVideoOff();
            }
        }

        private void recupVideo_Click(object sender, EventArgs e)
        {
            string chemin = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "TelloVideos");
            OpenFileDialog videoCapture = new OpenFileDialog();
            videoCapture.Filter = "Fichiers vidéo (*.avi)|*.avi";
            videoCapture.Multiselect = false;
            videoCapture.CheckFileExists = true;
            videoCapture.InitialDirectory = chemin;
            //Boîte de dialogue pour choisir un fichier vidéo et ouverture dans le lecteur intégré à l'application
            if ( videoCapture.ShowDialog() == DialogResult.OK)
            {
                axWindowsMediaPlayer1.Visible = true;
                axWindowsMediaPlayer1.URL = videoCapture.FileName;
            }
        }





        //méthode pour éxécuter un script de commandes préenregistré pour le drone
        private void script_Click(object sender, EventArgs e)
        {
            OpenFileDialog text = new OpenFileDialog();
            text.Filter = "Fichiers texte (*.txt)|*.txt";
            text.Multiselect = false;
            text.CheckFileExists = true;*
            if(text.ShowDialog() == DialogResult.OK)
            {

                planDeVol.ExecutionDuFichier(planDeVol.lectureFichier(text.FileName), drone);
            }

        }
    }
}

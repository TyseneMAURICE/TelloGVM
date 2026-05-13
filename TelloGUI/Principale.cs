using ProgramTello;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media;
namespace TelloGUI
{
    
    public partial class Principale : Form
    {

        TelloLibrary.Tello drone;
        mouvementDuDrone telloV;
        Protocole programme;
        TelloVideo telloVideo;

        public Principale()
        {
            InitializeComponent();

            drone = new TelloLibrary.Tello("192.168.10.1");
            telloV = new mouvementDuDrone(drone);
            programme = new Protocole(drone);
            telloVideo = new TelloVideo(drone);
        }




        private void Principale_Load(object sender, EventArgs e)
        {
            var saisiClavier = "";
            switch (saisiClavier)
            {
                case "z":
                    FlecheHaut_Click(sender, e);
                    break;
                case "q":
                    FlecheGauche_Click(sender, e);
                    break;
                case "s":
                    FlecheBas_Click(sender, e);
                    break;
                case "d":
                    flecheDroite_Click(sender, e);
                    break;
                case "e":
                    rotationDroite_Click(sender, e);
                    break;
                case "a":
                    rotationGauche_Click(sender, e);
                    break;
                case "m":
                    Monter_Click(sender, e);
                    break;
                case "l":
                    Descendre_Click(sender, e);
                    break;
                case "n":
                    Atterrir_Click(sender, e);
                    break;
                case "o":
                    button1_Click(sender, e);
                    break;
            }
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
            string chemin = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "tello_video.avi");
            OpenFileDialog videoCapture = new OpenFileDialog();
            videoCapture.Filter = "Fichiers vidéo (*.avi;*.mp4)|*.avi;*.mp4|Tous les fichiers (*.*)|*.*";
            videoCapture.Multiselect = false;
            videoCapture.CheckFileExists = true;
            videoCapture.InitialDirectory = chemin;
            //Boîte de dialogue pour choisir un fichier vidéo
            videoCapture.ShowDialog();

            //ouverture de la  vidéo
            MediaElement mediaElement = new MediaElement();
            try
            {
                mediaElement.Source = new Uri(videoCapture.FileName);
                mediaElement.LoadedBehavior = MediaState.Manual;
                mediaElement.UnloadedBehavior = MediaState.Manual;
                mediaElement.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la lecture de la vidéo : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

    }
}

namespace TelloGUI
{
    partial class Principale
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Principale));
            flecheDroite = new Button();
            FlecheHaut = new Button();
            FlecheGauche = new Button();
            FlecheBas = new Button();
            Décoller = new Button();
            NvBatterie = new Label();
            TempsVolTello = new Label();
            NvBatt = new Label();
            Tvol = new Label();
            Monter = new Button();
            Descendre = new Button();
            Htello = new Label();
            NvHauteur = new Label();
            Atterrir = new Button();
            rotationDroite = new Button();
            rotationGauche = new Button();
            recupVideo = new Button();
            fluxVideo = new CheckBox();
            script = new Button();
            Éditer = new Button();
            axWindowsMediaPlayer1 = new AxWMPLib.AxWindowsMediaPlayer();
            ((System.ComponentModel.ISupportInitialize)axWindowsMediaPlayer1).BeginInit();
            SuspendLayout();
            // 
            // flecheDroite
            // 
            flecheDroite.Image = (Image)resources.GetObject("flecheDroite.Image");
            flecheDroite.Location = new Point(944, 411);
            flecheDroite.Name = "flecheDroite";
            flecheDroite.Size = new Size(95, 26);
            flecheDroite.TabIndex = 0;
            flecheDroite.UseVisualStyleBackColor = true;
            flecheDroite.Click += flecheDroite_Click;
            // 
            // FlecheHaut
            // 
            FlecheHaut.Image = (Image)resources.GetObject("FlecheHaut.Image");
            FlecheHaut.Location = new Point(894, 297);
            FlecheHaut.Name = "FlecheHaut";
            FlecheHaut.Size = new Size(33, 98);
            FlecheHaut.TabIndex = 1;
            FlecheHaut.UseVisualStyleBackColor = true;
            FlecheHaut.Click += FlecheHaut_Click;
            // 
            // FlecheGauche
            // 
            FlecheGauche.Image = (Image)resources.GetObject("FlecheGauche.Image");
            FlecheGauche.Location = new Point(779, 411);
            FlecheGauche.Name = "FlecheGauche";
            FlecheGauche.Size = new Size(92, 26);
            FlecheGauche.TabIndex = 2;
            FlecheGauche.UseVisualStyleBackColor = true;
            FlecheGauche.Click += FlecheGauche_Click;
            // 
            // FlecheBas
            // 
            FlecheBas.Image = (Image)resources.GetObject("FlecheBas.Image");
            FlecheBas.Location = new Point(894, 441);
            FlecheBas.Name = "FlecheBas";
            FlecheBas.Size = new Size(33, 95);
            FlecheBas.TabIndex = 3;
            FlecheBas.UseVisualStyleBackColor = true;
            FlecheBas.Click += FlecheBas_Click;
            // 
            // Décoller
            // 
            Décoller.Location = new Point(12, 118);
            Décoller.Name = "Décoller";
            Décoller.Size = new Size(75, 23);
            Décoller.TabIndex = 4;
            Décoller.Text = "Décoller";
            Décoller.UseVisualStyleBackColor = true;
            Décoller.Click += button1_Click;
            // 
            // NvBatterie
            // 
            NvBatterie.AutoSize = true;
            NvBatterie.Location = new Point(12, 22);
            NvBatterie.Name = "NvBatterie";
            NvBatterie.Size = new Size(109, 15);
            NvBatterie.TabIndex = 7;
            NvBatterie.Text = "Niveau de batterie :";
            // 
            // TempsVolTello
            // 
            TempsVolTello.AutoSize = true;
            TempsVolTello.Location = new Point(12, 59);
            TempsVolTello.Name = "TempsVolTello";
            TempsVolTello.Size = new Size(83, 15);
            TempsVolTello.TabIndex = 8;
            TempsVolTello.Text = "Temps de vol :";
            // 
            // NvBatt
            // 
            NvBatt.AutoSize = true;
            NvBatt.Location = new Point(139, 22);
            NvBatt.Name = "NvBatt";
            NvBatt.Size = new Size(0, 15);
            NvBatt.TabIndex = 9;
            // 
            // Tvol
            // 
            Tvol.AutoSize = true;
            Tvol.Location = new Point(119, 59);
            Tvol.Name = "Tvol";
            Tvol.Size = new Size(0, 15);
            Tvol.TabIndex = 10;
            // 
            // Monter
            // 
            Monter.Image = (Image)resources.GetObject("Monter.Image");
            Monter.Location = new Point(60, 305);
            Monter.Name = "Monter";
            Monter.Size = new Size(35, 90);
            Monter.TabIndex = 11;
            Monter.UseVisualStyleBackColor = true;
            Monter.Click += Monter_Click;
            // 
            // Descendre
            // 
            Descendre.Image = (Image)resources.GetObject("Descendre.Image");
            Descendre.Location = new Point(60, 441);
            Descendre.Name = "Descendre";
            Descendre.Size = new Size(35, 90);
            Descendre.TabIndex = 12;
            Descendre.UseVisualStyleBackColor = true;
            Descendre.Click += Descendre_Click;
            // 
            // Htello
            // 
            Htello.AutoSize = true;
            Htello.Location = new Point(12, 88);
            Htello.Name = "Htello";
            Htello.Size = new Size(56, 15);
            Htello.TabIndex = 13;
            Htello.Text = "Hauteur :";
            // 
            // NvHauteur
            // 
            NvHauteur.AutoSize = true;
            NvHauteur.Location = new Point(83, 88);
            NvHauteur.Name = "NvHauteur";
            NvHauteur.Size = new Size(0, 15);
            NvHauteur.TabIndex = 14;
            // 
            // Atterrir
            // 
            Atterrir.Location = new Point(12, 147);
            Atterrir.Name = "Atterrir";
            Atterrir.Size = new Size(75, 23);
            Atterrir.TabIndex = 15;
            Atterrir.Text = "Atterrir";
            Atterrir.UseVisualStyleBackColor = true;
            Atterrir.Click += Atterrir_Click;
            // 
            // rotationDroite
            // 
            rotationDroite.Image = (Image)resources.GetObject("rotationDroite.Image");
            rotationDroite.Location = new Point(819, 332);
            rotationDroite.Name = "rotationDroite";
            rotationDroite.Size = new Size(42, 63);
            rotationDroite.TabIndex = 16;
            rotationDroite.UseVisualStyleBackColor = true;
            rotationDroite.Click += rotationDroite_Click;
            // 
            // rotationGauche
            // 
            rotationGauche.Image = (Image)resources.GetObject("rotationGauche.Image");
            rotationGauche.Location = new Point(954, 332);
            rotationGauche.Name = "rotationGauche";
            rotationGauche.Size = new Size(37, 62);
            rotationGauche.TabIndex = 17;
            rotationGauche.UseVisualStyleBackColor = true;
            rotationGauche.Click += rotationGauche_Click;
            // 
            // recupVideo
            // 
            recupVideo.Location = new Point(12, 201);
            recupVideo.Name = "recupVideo";
            recupVideo.Size = new Size(131, 23);
            recupVideo.TabIndex = 20;
            recupVideo.Text = "Regarder la Video";
            recupVideo.UseVisualStyleBackColor = true;
            recupVideo.Click += recupVideo_Click;
            // 
            // fluxVideo
            // 
            fluxVideo.AutoSize = true;
            fluxVideo.Location = new Point(12, 176);
            fluxVideo.Name = "fluxVideo";
            fluxVideo.Size = new Size(167, 19);
            fluxVideo.TabIndex = 21;
            fluxVideo.Text = "Enregistrer/Arrêter la vidéo";
            fluxVideo.UseVisualStyleBackColor = true;
            fluxVideo.CheckedChanged += fluxVideo_CheckedChanged;
            // 
            // script
            // 
            script.Location = new Point(860, 22);
            script.Name = "script";
            script.Size = new Size(179, 29);
            script.TabIndex = 22;
            script.Text = "Éxécuter un fichier (script)";
            script.UseVisualStyleBackColor = true;
            script.Click += script_Click;
            // 
            // Éditer
            // 
            Éditer.Location = new Point(744, 22);
            Éditer.Name = "Éditer";
            Éditer.Size = new Size(110, 29);
            Éditer.TabIndex = 23;
            Éditer.Text = "Éditer un fichier";
            Éditer.UseVisualStyleBackColor = true;
            // 
            // axWindowsMediaPlayer1
            // 
            axWindowsMediaPlayer1.Enabled = true;
            axWindowsMediaPlayer1.Location = new Point(185, 118);
            axWindowsMediaPlayer1.Name = "axWindowsMediaPlayer1";
            axWindowsMediaPlayer1.OcxState = (AxHost.State)resources.GetObject("axWindowsMediaPlayer1.OcxState");
            axWindowsMediaPlayer1.Size = new Size(588, 373);
            axWindowsMediaPlayer1.TabIndex = 24;
            axWindowsMediaPlayer1.Visible = false;
            // 
            // Principale
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1075, 595);
            Controls.Add(axWindowsMediaPlayer1);
            Controls.Add(Éditer);
            Controls.Add(script);
            Controls.Add(fluxVideo);
            Controls.Add(recupVideo);
            Controls.Add(rotationGauche);
            Controls.Add(rotationDroite);
            Controls.Add(Atterrir);
            Controls.Add(NvHauteur);
            Controls.Add(Htello);
            Controls.Add(Descendre);
            Controls.Add(Monter);
            Controls.Add(Tvol);
            Controls.Add(NvBatt);
            Controls.Add(TempsVolTello);
            Controls.Add(NvBatterie);
            Controls.Add(Décoller);
            Controls.Add(FlecheBas);
            Controls.Add(FlecheGauche);
            Controls.Add(FlecheHaut);
            Controls.Add(flecheDroite);
            Name = "Principale";
            Text = "Tello";
            ((System.ComponentModel.ISupportInitialize)axWindowsMediaPlayer1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button flecheDroite;
        private Button FlecheHaut;
        private Button FlecheGauche;
        private Button FlecheBas;
        private Button Décoller;
        private Label NvBatterie;
        private Label TempsVolTello;
        private Label NvBatt;
        private Label Tvol;
        private Button Monter;
        private Button Descendre;
        private Label Htello;
        private Label NvHauteur;
        private Button Atterrir;
        private Button rotationDroite;
        private Button rotationGauche;
        private Button recupVideo;
        private CheckBox fluxVideo;
        private Button script;
        private Button Éditer;
        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer1;
    }
}

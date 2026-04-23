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
            Décoller.Location = new Point(139, 411);
            Décoller.Name = "Décoller";
            Décoller.Size = new Size(75, 23);
            Décoller.TabIndex = 4;
            Décoller.Text = "Décoller";
            Décoller.UseVisualStyleBackColor = true;
            Décoller.Click += button1_Click;
            // 
            // Principale
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1075, 595);
            Controls.Add(Décoller);
            Controls.Add(FlecheBas);
            Controls.Add(FlecheGauche);
            Controls.Add(FlecheHaut);
            Controls.Add(flecheDroite);
            Name = "Principale";
            Text = "Tello";
            Load += Principale_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button flecheDroite;
        private Button FlecheHaut;
        private Button FlecheGauche;
        private Button FlecheBas;
        private Button Décoller;
    }
}

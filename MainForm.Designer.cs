namespace localisationdesvehicule
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonDemarrer = new System.Windows.Forms.Button();
            this.buttonArreter = new System.Windows.Forms.Button();
            this.labelStatut = new System.Windows.Forms.Label();
            this.panelCarte = new System.Windows.Forms.Panel();
            this.gmap = new GMap.NET.WindowsForms.GMapControl();
            this.panelCarte.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonDemarrer
            // 
            this.buttonDemarrer.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonDemarrer.Location = new System.Drawing.Point(0, 0);
            this.buttonDemarrer.Name = "buttonDemarrer";
            this.buttonDemarrer.Size = new System.Drawing.Size(978, 40);
            this.buttonDemarrer.TabIndex = 0;
            this.buttonDemarrer.Text = "Démarrer";
            this.buttonDemarrer.UseVisualStyleBackColor = true;
            this.buttonDemarrer.Click += new System.EventHandler(this.buttonDemarrer_Click);
            // 
            // buttonArreter
            // 
            this.buttonArreter.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonArreter.Location = new System.Drawing.Point(0, 40);
            this.buttonArreter.Name = "buttonArreter";
            this.buttonArreter.Size = new System.Drawing.Size(978, 40);
            this.buttonArreter.TabIndex = 1;
            this.buttonArreter.Text = "Arrêter";
            this.buttonArreter.UseVisualStyleBackColor = true;
            this.buttonArreter.Click += new System.EventHandler(this.buttonArreter_Click);
            // 
            // labelStatut
            // 
            this.labelStatut.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelStatut.Location = new System.Drawing.Point(0, 80);
            this.labelStatut.Name = "labelStatut";
            this.labelStatut.Size = new System.Drawing.Size(978, 29);
            this.labelStatut.TabIndex = 2;
            this.labelStatut.Text = "Statut : Simulation arrêtée";
            this.labelStatut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelCarte
            // 
            this.panelCarte.Controls.Add(this.gmap);
            this.panelCarte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCarte.Location = new System.Drawing.Point(0, 109);
            this.panelCarte.Name = "panelCarte";
            this.panelCarte.Size = new System.Drawing.Size(978, 535);
            this.panelCarte.TabIndex = 3;
            // 
            // gmap
            // 
            this.gmap.Bearing = 0F;
            this.gmap.CanDragMap = true;
            this.gmap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gmap.EmptyTileColor = System.Drawing.Color.Navy;
            this.gmap.GrayScaleMode = false;
            this.gmap.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.gmap.LevelsKeepInMemmory = 5;
            this.gmap.Location = new System.Drawing.Point(0, 0);
            this.gmap.MarkersEnabled = true;
            this.gmap.MaxZoom = 2;
            this.gmap.MinZoom = 2;
            this.gmap.MouseWheelZoomEnabled = true;
            this.gmap.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            this.gmap.Name = "gmap";
            this.gmap.NegativeMode = false;
            this.gmap.PolygonsEnabled = true;
            this.gmap.RetryLoadTile = 0;
            this.gmap.RoutesEnabled = true;
            this.gmap.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.gmap.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
            this.gmap.ShowTileGridLines = false;
            this.gmap.Size = new System.Drawing.Size(978, 535);
            this.gmap.TabIndex = 0;
            this.gmap.Zoom = 0D;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 644);
            this.Controls.Add(this.panelCarte);
            this.Controls.Add(this.labelStatut);
            this.Controls.Add(this.buttonArreter);
            this.Controls.Add(this.buttonDemarrer);
            this.Name = "MainForm";
            this.Text = "Localisation des véhicules de sécurité";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panelCarte.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonDemarrer;
        private System.Windows.Forms.Button buttonArreter;
        private System.Windows.Forms.Label labelStatut;
        private System.Windows.Forms.Panel panelCarte;
        private GMap.NET.WindowsForms.GMapControl gmap;
    }
}


namespace AppGestionRecrutement
{
    partial class frmMDI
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
            this.mnuPrincipal = new System.Windows.Forms.MenuStrip();
            this.mnuAction = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTableauDeBord = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuDeconnexion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuitter = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGestion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOffres = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDemandeCreer = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDemandes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuUtilisateurs = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSep3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuPrincipal.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnuPrincipal
            // 
            this.mnuPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuAction, this.mnuGestion });
            this.mnuPrincipal.Location = new System.Drawing.Point(0, 0);
            this.mnuPrincipal.Name = "mnuPrincipal";
            this.mnuPrincipal.Size = new System.Drawing.Size(800, 24);
            this.mnuPrincipal.TabIndex = 0;
            this.mnuPrincipal.Text = "menuStrip1";
            // 
            // mnuAction
            // 
            this.mnuAction.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuTableauDeBord, this.mnuSep1, this.mnuDeconnexion, this.mnuQuitter });
            this.mnuAction.Name = "mnuAction";
            this.mnuAction.Size = new System.Drawing.Size(54, 20);
            this.mnuAction.Text = "&Action";
            // 
            // mnuTableauDeBord
            // 
            this.mnuTableauDeBord.Name = "mnuTableauDeBord";
            this.mnuTableauDeBord.Size = new System.Drawing.Size(158, 22);
            this.mnuTableauDeBord.Text = "Tableau de bord";
            this.mnuTableauDeBord.Click += new System.EventHandler(this.mnuTableauDeBord_Click);
            // 
            // mnuSep1
            // 
            this.mnuSep1.Name = "mnuSep1";
            this.mnuSep1.Size = new System.Drawing.Size(155, 6);
            // 
            // mnuDeconnexion
            // 
            this.mnuDeconnexion.Name = "mnuDeconnexion";
            this.mnuDeconnexion.Size = new System.Drawing.Size(158, 22);
            this.mnuDeconnexion.Text = "&Déconnexion";
            this.mnuDeconnexion.Click += new System.EventHandler(this.mnuDeconnexion_Click);
            // 
            // mnuQuitter
            // 
            this.mnuQuitter.Name = "mnuQuitter";
            this.mnuQuitter.Size = new System.Drawing.Size(158, 22);
            this.mnuQuitter.Text = "&Quitter";
            this.mnuQuitter.Click += new System.EventHandler(this.mnuQuitter_Click);
            // 
            // mnuGestion
            // 
            this.mnuGestion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuOffres, this.mnuDemandeCreer, this.mnuDemandes, this.mnuSep2, this.mnuUtilisateurs });
            this.mnuGestion.Name = "mnuGestion";
            this.mnuGestion.Size = new System.Drawing.Size(59, 20);
            this.mnuGestion.Text = "&Gestion";
            // 
            // mnuOffres
            // 
            this.mnuOffres.Name = "mnuOffres";
            this.mnuOffres.Size = new System.Drawing.Size(206, 22);
            this.mnuOffres.Text = "&Offres d\'emploi";
            this.mnuOffres.Click += new System.EventHandler(this.mnuOffres_Click);
            // 
            // mnuDemandeCreer
            // 
            this.mnuDemandeCreer.Name = "mnuDemandeCreer";
            this.mnuDemandeCreer.Size = new System.Drawing.Size(206, 22);
            this.mnuDemandeCreer.Text = "&Demander une ouverture";
            this.mnuDemandeCreer.Click += new System.EventHandler(this.mnuDemandeCreer_Click);
            // 
            // mnuDemandes
            // 
            this.mnuDemandes.Name = "mnuDemandes";
            this.mnuDemandes.Size = new System.Drawing.Size(206, 22);
            this.mnuDemandes.Text = "&Demandes";
            this.mnuDemandes.Click += new System.EventHandler(this.mnuDemandes_Click);
            // 
            // mnuSep2
            // 
            this.mnuSep2.Name = "mnuSep2";
            this.mnuSep2.Size = new System.Drawing.Size(203, 6);
            // 
            // mnuUtilisateurs
            // 
            this.mnuUtilisateurs.Name = "mnuUtilisateurs";
            this.mnuUtilisateurs.Size = new System.Drawing.Size(206, 22);
            this.mnuUtilisateurs.Text = "&Utilisateurs";
            this.mnuUtilisateurs.Click += new System.EventHandler(this.mnuUtilisateurs_Click);
            // 
            // mnuSep3
            //
            this.mnuSep3.Name = "mnuSep3";
            this.mnuSep3.Size = new System.Drawing.Size(6, 6);
            //
            // frmMDI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.mnuPrincipal);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.mnuPrincipal;
            this.Name = "frmMDI";
            this.Text = "Gestion de Recrutement";
            this.Load += new System.EventHandler(this.frmMDI_Load);
            this.mnuPrincipal.ResumeLayout(false);
            this.mnuPrincipal.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuPrincipal;
        private System.Windows.Forms.ToolStripMenuItem mnuAction;
        private System.Windows.Forms.ToolStripMenuItem mnuTableauDeBord;
        private System.Windows.Forms.ToolStripSeparator mnuSep1;
        private System.Windows.Forms.ToolStripMenuItem mnuQuitter;
        private System.Windows.Forms.ToolStripMenuItem mnuGestion;
        private System.Windows.Forms.ToolStripMenuItem mnuOffres;
        private System.Windows.Forms.ToolStripMenuItem mnuDemandeCreer;
        private System.Windows.Forms.ToolStripMenuItem mnuDemandes;
        private System.Windows.Forms.ToolStripSeparator mnuSep2;
        private System.Windows.Forms.ToolStripMenuItem mnuUtilisateurs;
    }
}

using System.ComponentModel;

namespace AppGestionRecrutement
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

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
            this.lblUtilisateurConnecte = new System.Windows.Forms.Label();
            this.btnDeconnexion = new System.Windows.Forms.Button();
            this.dgvMesDemandes = new System.Windows.Forms.DataGridView();
            this.btnUtilisateursListe = new System.Windows.Forms.Button();
            this.btnDemandesListe = new System.Windows.Forms.Button();
            this.btnDemandeCreer = new System.Windows.Forms.Button();
            this.btnOffresListe = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMesDemandes)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUtilisateurConnecte
            // 
            this.lblUtilisateurConnecte.AutoSize = true;
            this.lblUtilisateurConnecte.Location = new System.Drawing.Point(16, 18);
            this.lblUtilisateurConnecte.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUtilisateurConnecte.Name = "lblUtilisateurConnecte";
            this.lblUtilisateurConnecte.Size = new System.Drawing.Size(0, 16);
            this.lblUtilisateurConnecte.TabIndex = 1;
            // 
            // btnDeconnexion
            // 
            this.btnDeconnexion.BackColor = System.Drawing.Color.White;
            this.btnDeconnexion.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnDeconnexion.FlatAppearance.BorderSize = 2;
            this.btnDeconnexion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeconnexion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDeconnexion.Location = new System.Drawing.Point(827, 447);
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(200, 32);
            this.btnDeconnexion.TabIndex = 7;
            this.btnDeconnexion.Text = "Déconnexion";
            this.btnDeconnexion.UseVisualStyleBackColor = false;
            this.btnDeconnexion.Click += new System.EventHandler(this.btnDeconnexion_Click);
            // 
            // dgvMesDemandes
            // 
            this.dgvMesDemandes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMesDemandes.BackgroundColor = System.Drawing.Color.White;
            this.dgvMesDemandes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMesDemandes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMesDemandes.Location = new System.Drawing.Point(224, 113);
            this.dgvMesDemandes.Name = "dgvMesDemandes";
            this.dgvMesDemandes.ReadOnly = true;
            this.dgvMesDemandes.RowHeadersVisible = false;
            this.dgvMesDemandes.RowHeadersWidth = 51;
            this.dgvMesDemandes.RowTemplate.Height = 24;
            this.dgvMesDemandes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMesDemandes.Size = new System.Drawing.Size(742, 257);
            this.dgvMesDemandes.TabIndex = 6;
            // 
            // btnUtilisateursListe
            // 
            this.btnUtilisateursListe.BackColor = System.Drawing.Color.White;
            this.btnUtilisateursListe.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnUtilisateursListe.FlatAppearance.BorderSize = 2;
            this.btnUtilisateursListe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUtilisateursListe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnUtilisateursListe.Location = new System.Drawing.Point(827, 50);
            this.btnUtilisateursListe.Margin = new System.Windows.Forms.Padding(4);
            this.btnUtilisateursListe.Name = "btnUtilisateursListe";
            this.btnUtilisateursListe.Size = new System.Drawing.Size(200, 28);
            this.btnUtilisateursListe.TabIndex = 5;
            this.btnUtilisateursListe.Text = "Gérer les utilisateurs";
            this.btnUtilisateursListe.UseVisualStyleBackColor = false;
            this.btnUtilisateursListe.Click += new System.EventHandler(this.btnUtilisateursListe_Click);
            // 
            // btnDemandesListe
            // 
            this.btnDemandesListe.BackColor = System.Drawing.Color.White;
            this.btnDemandesListe.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnDemandesListe.FlatAppearance.BorderSize = 2;
            this.btnDemandesListe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDemandesListe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDemandesListe.Location = new System.Drawing.Point(525, 50);
            this.btnDemandesListe.Margin = new System.Windows.Forms.Padding(4);
            this.btnDemandesListe.Name = "btnDemandesListe";
            this.btnDemandesListe.Size = new System.Drawing.Size(293, 28);
            this.btnDemandesListe.TabIndex = 4;
            this.btnDemandesListe.Text = "Gérer les demandes d\'ouverture";
            this.btnDemandesListe.UseVisualStyleBackColor = false;
            this.btnDemandesListe.Click += new System.EventHandler(this.btnDemandesListe_Click);
            // 
            // btnDemandeCreer
            // 
            this.btnDemandeCreer.BackColor = System.Drawing.Color.White;
            this.btnDemandeCreer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnDemandeCreer.FlatAppearance.BorderSize = 2;
            this.btnDemandeCreer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDemandeCreer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDemandeCreer.Location = new System.Drawing.Point(224, 50);
            this.btnDemandeCreer.Margin = new System.Windows.Forms.Padding(4);
            this.btnDemandeCreer.Name = "btnDemandeCreer";
            this.btnDemandeCreer.Size = new System.Drawing.Size(293, 28);
            this.btnDemandeCreer.TabIndex = 3;
            this.btnDemandeCreer.Text = "Demander une ouverture de poste";
            this.btnDemandeCreer.UseVisualStyleBackColor = false;
            this.btnDemandeCreer.Click += new System.EventHandler(this.btnDemandeCreer_Click);
            // 
            // btnOffresListe
            // 
            this.btnOffresListe.BackColor = System.Drawing.Color.White;
            this.btnOffresListe.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnOffresListe.FlatAppearance.BorderSize = 2;
            this.btnOffresListe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOffresListe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnOffresListe.Location = new System.Drawing.Point(16, 50);
            this.btnOffresListe.Margin = new System.Windows.Forms.Padding(4);
            this.btnOffresListe.Name = "btnOffresListe";
            this.btnOffresListe.Size = new System.Drawing.Size(200, 28);
            this.btnOffresListe.TabIndex = 2;
            this.btnOffresListe.Text = "Gérer les offres";
            this.btnOffresListe.UseVisualStyleBackColor = false;
            this.btnOffresListe.Click += new System.EventHandler(this.btnOffresListe_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1045, 505);
            this.ControlBox = false;
            this.Controls.Add(this.btnDeconnexion);
            this.Controls.Add(this.dgvMesDemandes);
            this.Controls.Add(this.btnUtilisateursListe);
            this.Controls.Add(this.btnDemandesListe);
            this.Controls.Add(this.btnDemandeCreer);
            this.Controls.Add(this.btnOffresListe);
            this.Controls.Add(this.lblUtilisateurConnecte);
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form2";
            this.Text = "Tableau de bord";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMesDemandes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUtilisateurConnecte;
        private System.Windows.Forms.Button btnDeconnexion;
        private System.Windows.Forms.DataGridView dgvMesDemandes;
        private System.Windows.Forms.Button btnUtilisateursListe;
        private System.Windows.Forms.Button btnDemandesListe;
        private System.Windows.Forms.Button btnDemandeCreer;
        private System.Windows.Forms.Button btnOffresListe;
    }
}
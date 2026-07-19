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
            this.btnOffresListe = new System.Windows.Forms.Button();
            this.btnDemandeCreer = new System.Windows.Forms.Button();
            this.btnDemandesListe = new System.Windows.Forms.Button();
            this.btnUtilisateursListe = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblUtilisateurConnecte
            //
            this.lblUtilisateurConnecte.AutoSize = true;
            this.lblUtilisateurConnecte.Location = new System.Drawing.Point(12, 15);
            this.lblUtilisateurConnecte.Name = "lblUtilisateurConnecte";
            this.lblUtilisateurConnecte.Size = new System.Drawing.Size(0, 13);
            this.lblUtilisateurConnecte.TabIndex = 1;
            //
            // btnOffresListe
            //
            this.btnOffresListe.BackColor = System.Drawing.Color.White;
            this.btnOffresListe.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnOffresListe.FlatAppearance.BorderSize = 2;
            this.btnOffresListe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOffresListe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnOffresListe.Location = new System.Drawing.Point(12, 41);
            this.btnOffresListe.Name = "btnOffresListe";
            this.btnOffresListe.Size = new System.Drawing.Size(150, 23);
            this.btnOffresListe.TabIndex = 2;
            this.btnOffresListe.Text = "Gérer les offres";
            this.btnOffresListe.UseVisualStyleBackColor = false;
            this.btnOffresListe.Click += new System.EventHandler(this.btnOffresListe_Click);
            //
            // btnDemandeCreer
            //
            this.btnDemandeCreer.BackColor = System.Drawing.Color.White;
            this.btnDemandeCreer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnDemandeCreer.FlatAppearance.BorderSize = 2;
            this.btnDemandeCreer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDemandeCreer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDemandeCreer.Location = new System.Drawing.Point(168, 41);
            this.btnDemandeCreer.Name = "btnDemandeCreer";
            this.btnDemandeCreer.Size = new System.Drawing.Size(220, 23);
            this.btnDemandeCreer.TabIndex = 3;
            this.btnDemandeCreer.Text = "Demander une ouverture de poste";
            this.btnDemandeCreer.UseVisualStyleBackColor = false;
            this.btnDemandeCreer.Click += new System.EventHandler(this.btnDemandeCreer_Click);
            //
            // btnDemandesListe
            //
            this.btnDemandesListe.BackColor = System.Drawing.Color.White;
            this.btnDemandesListe.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnDemandesListe.FlatAppearance.BorderSize = 2;
            this.btnDemandesListe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDemandesListe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDemandesListe.Location = new System.Drawing.Point(394, 41);
            this.btnDemandesListe.Name = "btnDemandesListe";
            this.btnDemandesListe.Size = new System.Drawing.Size(220, 23);
            this.btnDemandesListe.TabIndex = 4;
            this.btnDemandesListe.Text = "Gérer les demandes d'ouverture";
            this.btnDemandesListe.UseVisualStyleBackColor = false;
            this.btnDemandesListe.Click += new System.EventHandler(this.btnDemandesListe_Click);
            //
            // btnUtilisateursListe
            //
            this.btnUtilisateursListe.BackColor = System.Drawing.Color.White;
            this.btnUtilisateursListe.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnUtilisateursListe.FlatAppearance.BorderSize = 2;
            this.btnUtilisateursListe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUtilisateursListe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnUtilisateursListe.Location = new System.Drawing.Point(620, 41);
            this.btnUtilisateursListe.Name = "btnUtilisateursListe";
            this.btnUtilisateursListe.Size = new System.Drawing.Size(150, 23);
            this.btnUtilisateursListe.TabIndex = 5;
            this.btnUtilisateursListe.Text = "Gérer les utilisateurs";
            this.btnUtilisateursListe.UseVisualStyleBackColor = false;
            this.btnUtilisateursListe.Click += new System.EventHandler(this.btnUtilisateursListe_Click);
            //
            // Form2
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(784, 410);
            this.Controls.Add(this.btnUtilisateursListe);
            this.Controls.Add(this.btnDemandesListe);
            this.Controls.Add(this.btnDemandeCreer);
            this.Controls.Add(this.btnOffresListe);
            this.Controls.Add(this.lblUtilisateurConnecte);
            this.Name = "Form2";
            this.Text = "Tableau de bord";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUtilisateurConnecte;
        private System.Windows.Forms.Button btnOffresListe;
        private System.Windows.Forms.Button btnDemandeCreer;
        private System.Windows.Forms.Button btnDemandesListe;
        private System.Windows.Forms.Button btnUtilisateursListe;
    }
}
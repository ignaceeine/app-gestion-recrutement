using System.ComponentModel;
using System.Windows.Forms;

namespace AppGestionRecrutement
{
    partial class FormOffresListe
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnActualiser = new System.Windows.Forms.Button();
            this.btnRapport = new System.Windows.Forms.Button();
            this.btnNouvelleOffre = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnPublier = new System.Windows.Forms.Button();
            this.btnArchiver = new System.Windows.Forms.Button();
            this.btnDeconnexion = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(16, 86);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(1013, 404);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnActualiser
            // 
            this.btnActualiser.BackColor = System.Drawing.Color.White;
            this.btnActualiser.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnActualiser.FlatAppearance.BorderSize = 2;
            this.btnActualiser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualiser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnActualiser.Location = new System.Drawing.Point(16, 15);
            this.btnActualiser.Margin = new System.Windows.Forms.Padding(4);
            this.btnActualiser.Name = "btnActualiser";
            this.btnActualiser.Size = new System.Drawing.Size(133, 28);
            this.btnActualiser.TabIndex = 1;
            this.btnActualiser.Text = "Actualiser";
            this.btnActualiser.UseVisualStyleBackColor = false;
            this.btnActualiser.Click += new System.EventHandler(this.btnActualiser_Click);
            // 
            // btnRapport
            // 
            this.btnRapport.BackColor = System.Drawing.Color.White;
            this.btnRapport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnRapport.FlatAppearance.BorderSize = 2;
            this.btnRapport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnRapport.Location = new System.Drawing.Point(157, 15);
            this.btnRapport.Margin = new System.Windows.Forms.Padding(4);
            this.btnRapport.Name = "btnRapport";
            this.btnRapport.Size = new System.Drawing.Size(160, 28);
            this.btnRapport.TabIndex = 2;
            this.btnRapport.Text = "Ouvrir le rapport";
            this.btnRapport.UseVisualStyleBackColor = false;
            this.btnRapport.Click += new System.EventHandler(this.btnRapport_Click);
            // 
            // btnNouvelleOffre
            // 
            this.btnNouvelleOffre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnNouvelleOffre.FlatAppearance.BorderSize = 0;
            this.btnNouvelleOffre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNouvelleOffre.ForeColor = System.Drawing.Color.Black;
            this.btnNouvelleOffre.Location = new System.Drawing.Point(325, 15);
            this.btnNouvelleOffre.Margin = new System.Windows.Forms.Padding(4);
            this.btnNouvelleOffre.Name = "btnNouvelleOffre";
            this.btnNouvelleOffre.Size = new System.Drawing.Size(133, 28);
            this.btnNouvelleOffre.TabIndex = 3;
            this.btnNouvelleOffre.Text = "Nouvelle offre";
            this.btnNouvelleOffre.UseVisualStyleBackColor = false;
            this.btnNouvelleOffre.Click += new System.EventHandler(this.btnNouvelleOffre_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.BackColor = System.Drawing.Color.White;
            this.btnModifier.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnModifier.FlatAppearance.BorderSize = 2;
            this.btnModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnModifier.Location = new System.Drawing.Point(467, 15);
            this.btnModifier.Margin = new System.Windows.Forms.Padding(4);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(133, 28);
            this.btnModifier.TabIndex = 4;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.UseVisualStyleBackColor = false;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnPublier
            // 
            this.btnPublier.BackColor = System.Drawing.Color.White;
            this.btnPublier.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnPublier.FlatAppearance.BorderSize = 2;
            this.btnPublier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPublier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnPublier.Location = new System.Drawing.Point(608, 15);
            this.btnPublier.Margin = new System.Windows.Forms.Padding(4);
            this.btnPublier.Name = "btnPublier";
            this.btnPublier.Size = new System.Drawing.Size(133, 28);
            this.btnPublier.TabIndex = 5;
            this.btnPublier.Text = "Publier";
            this.btnPublier.UseVisualStyleBackColor = false;
            this.btnPublier.Click += new System.EventHandler(this.btnPublier_Click);
            // 
            // btnArchiver
            // 
            this.btnArchiver.BackColor = System.Drawing.Color.White;
            this.btnArchiver.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnArchiver.FlatAppearance.BorderSize = 2;
            this.btnArchiver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnArchiver.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnArchiver.Location = new System.Drawing.Point(749, 15);
            this.btnArchiver.Margin = new System.Windows.Forms.Padding(4);
            this.btnArchiver.Name = "btnArchiver";
            this.btnArchiver.Size = new System.Drawing.Size(133, 28);
            this.btnArchiver.TabIndex = 6;
            this.btnArchiver.Text = "Archiver";
            this.btnArchiver.UseVisualStyleBackColor = false;
            this.btnArchiver.Click += new System.EventHandler(this.btnArchiver_Click);
            // 
            // btnDeconnexion
            // 
            this.btnDeconnexion.Location = new System.Drawing.Point(918, 15);
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(111, 28);
            this.btnDeconnexion.TabIndex = 7;
            this.btnDeconnexion.Text = "Déconnexion";
            this.btnDeconnexion.UseVisualStyleBackColor = true;
            this.btnDeconnexion.Click += new System.EventHandler(this.btnDeconnexion_Click);
            // 
            // FormOffresListe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1045, 505);
            this.ControlBox = false;
            this.Controls.Add(this.btnDeconnexion);
            this.Controls.Add(this.btnArchiver);
            this.Controls.Add(this.btnPublier);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnNouvelleOffre);
            this.Controls.Add(this.btnRapport);
            this.Controls.Add(this.btnActualiser);
            this.Controls.Add(this.dataGridView1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormOffresListe";
            this.Text = "Liste des offres d\'emploi";
            this.Load += new System.EventHandler(this.FormOffresListe_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnActualiser;
        private System.Windows.Forms.Button btnRapport;
        private System.Windows.Forms.Button btnNouvelleOffre;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnPublier;
        private System.Windows.Forms.Button btnArchiver;
        private Button btnDeconnexion;
    }
}

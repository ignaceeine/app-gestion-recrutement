namespace AppGestionRecrutement
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblUtilisateurConnecte = new System.Windows.Forms.Label();
            this.dgvMesDemandes = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMesDemandes)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblUtilisateurConnecte);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1045, 40);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblUtilisateurConnecte
            // 
            this.lblUtilisateurConnecte.AutoSize = true;
            this.lblUtilisateurConnecte.Location = new System.Drawing.Point(16, 12);
            this.lblUtilisateurConnecte.Name = "lblUtilisateurConnecte";
            this.lblUtilisateurConnecte.Size = new System.Drawing.Size(0, 13);
            this.lblUtilisateurConnecte.TabIndex = 0;
            // 
            // dgvMesDemandes
            // 
            this.dgvMesDemandes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMesDemandes.BackgroundColor = System.Drawing.Color.White;
            this.dgvMesDemandes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMesDemandes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMesDemandes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMesDemandes.Location = new System.Drawing.Point(0, 40);
            this.dgvMesDemandes.Name = "dgvMesDemandes";
            this.dgvMesDemandes.ReadOnly = true;
            this.dgvMesDemandes.RowHeadersVisible = false;
            this.dgvMesDemandes.RowHeadersWidth = 51;
            this.dgvMesDemandes.RowTemplate.Height = 24;
            this.dgvMesDemandes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMesDemandes.Size = new System.Drawing.Size(1045, 465);
            this.dgvMesDemandes.TabIndex = 1;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1045, 505);
            this.Controls.Add(this.dgvMesDemandes);
            this.Controls.Add(this.pnlHeader);
            this.Name = "Form2";
            this.Text = "Tableau de bord";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMesDemandes)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblUtilisateurConnecte;
        private System.Windows.Forms.DataGridView dgvMesDemandes;
    }
}

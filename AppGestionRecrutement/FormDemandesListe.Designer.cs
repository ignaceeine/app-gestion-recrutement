using System.ComponentModel;
using System.Windows.Forms;

namespace AppGestionRecrutement
{
    partial class FormDemandesListe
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
            this.cmbStatut = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnRapport = new System.Windows.Forms.Button();
            this.btnApprouver = new System.Windows.Forms.Button();
            this.btnRejeter = new System.Windows.Forms.Button();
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
            this.dataGridView1.Location = new System.Drawing.Point(16, 50);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(1013, 439);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // cmbStatut
            // 
            this.cmbStatut.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatut.FormattingEnabled = true;
            this.cmbStatut.Location = new System.Drawing.Point(107, 15);
            this.cmbStatut.Margin = new System.Windows.Forms.Padding(4);
            this.cmbStatut.Name = "cmbStatut";
            this.cmbStatut.Size = new System.Drawing.Size(199, 24);
            this.cmbStatut.TabIndex = 1;
            this.cmbStatut.SelectedIndexChanged += new System.EventHandler(this.cmbStatut_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.label1.Location = new System.Drawing.Point(16, 18);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Filtrer par :";
            // 
            // btnRapport
            // 
            this.btnRapport.BackColor = System.Drawing.Color.White;
            this.btnRapport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnRapport.FlatAppearance.BorderSize = 2;
            this.btnRapport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnRapport.Location = new System.Drawing.Point(315, 15);
            this.btnRapport.Margin = new System.Windows.Forms.Padding(4);
            this.btnRapport.Name = "btnRapport";
            this.btnRapport.Size = new System.Drawing.Size(133, 28);
            this.btnRapport.TabIndex = 3;
            this.btnRapport.Text = "Voir le rapport";
            this.btnRapport.UseVisualStyleBackColor = false;
            this.btnRapport.Click += new System.EventHandler(this.btnRapport_Click);
            // 
            // btnApprouver
            // 
            this.btnApprouver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnApprouver.FlatAppearance.BorderSize = 0;
            this.btnApprouver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApprouver.ForeColor = System.Drawing.Color.Black;
            this.btnApprouver.Location = new System.Drawing.Point(456, 15);
            this.btnApprouver.Margin = new System.Windows.Forms.Padding(4);
            this.btnApprouver.Name = "btnApprouver";
            this.btnApprouver.Size = new System.Drawing.Size(133, 28);
            this.btnApprouver.TabIndex = 4;
            this.btnApprouver.Text = "Approuver";
            this.btnApprouver.UseVisualStyleBackColor = false;
            this.btnApprouver.Click += new System.EventHandler(this.btnApprouver_Click);
            // 
            // btnRejeter
            // 
            this.btnRejeter.BackColor = System.Drawing.Color.White;
            this.btnRejeter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnRejeter.FlatAppearance.BorderSize = 2;
            this.btnRejeter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejeter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnRejeter.Location = new System.Drawing.Point(597, 15);
            this.btnRejeter.Margin = new System.Windows.Forms.Padding(4);
            this.btnRejeter.Name = "btnRejeter";
            this.btnRejeter.Size = new System.Drawing.Size(133, 28);
            this.btnRejeter.TabIndex = 5;
            this.btnRejeter.Text = "Rejeter";
            this.btnRejeter.UseVisualStyleBackColor = false;
            this.btnRejeter.Click += new System.EventHandler(this.btnRejeter_Click);
            // 
            // btnDeconnexion
            // 
            this.btnDeconnexion.Location = new System.Drawing.Point(899, 15);
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(130, 28);
            this.btnDeconnexion.TabIndex = 6;
            this.btnDeconnexion.Text = "Déconnexion";
            this.btnDeconnexion.UseVisualStyleBackColor = true;
            this.btnDeconnexion.Click += new System.EventHandler(this.btnDeconnexion_Click);
            // 
            // FormDemandesListe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1045, 505);
            this.ControlBox = false;
            this.Controls.Add(this.btnDeconnexion);
            this.Controls.Add(this.btnRejeter);
            this.Controls.Add(this.btnApprouver);
            this.Controls.Add(this.btnRapport);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbStatut);
            this.Controls.Add(this.dataGridView1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormDemandesListe";
            this.Text = "Gestion des demandes d\'ouverture de poste";
            this.Load += new System.EventHandler(this.FormDemandesListe_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox cmbStatut;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnRapport;
        private System.Windows.Forms.Button btnApprouver;
        private System.Windows.Forms.Button btnRejeter;
        private Button btnDeconnexion;
    }
}

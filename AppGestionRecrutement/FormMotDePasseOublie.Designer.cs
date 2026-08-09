namespace AppGestionRecrutement
{
    partial class FormMotDePasseOublie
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
            this.btnEnvoyerOtp = new System.Windows.Forms.Button();
            this.txtIdentifiant = new System.Windows.Forms.TextBox();
            this.lblIdentifiant = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtOtp = new System.Windows.Forms.TextBox();
            this.txtNouveauMdp = new System.Windows.Forms.TextBox();
            this.txtConfirmerMdp = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnReinitialiser = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnEnvoyerOtp
            // 
            this.btnEnvoyerOtp.BackColor = System.Drawing.Color.White;
            this.btnEnvoyerOtp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnEnvoyerOtp.FlatAppearance.BorderSize = 2;
            this.btnEnvoyerOtp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnvoyerOtp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnEnvoyerOtp.Location = new System.Drawing.Point(324, 130);
            this.btnEnvoyerOtp.Name = "btnEnvoyerOtp";
            this.btnEnvoyerOtp.Size = new System.Drawing.Size(152, 30);
            this.btnEnvoyerOtp.TabIndex = 0;
            this.btnEnvoyerOtp.Text = "Envoyer le code";
            this.btnEnvoyerOtp.UseVisualStyleBackColor = false;
            this.btnEnvoyerOtp.Click += new System.EventHandler(this.btnEnvoyerOtp_Click);
            // 
            // txtIdentifiant
            // 
            this.txtIdentifiant.Location = new System.Drawing.Point(360, 80);
            this.txtIdentifiant.Name = "txtIdentifiant";
            this.txtIdentifiant.Size = new System.Drawing.Size(200, 22);
            this.txtIdentifiant.TabIndex = 1;
            // 
            // lblIdentifiant
            // 
            this.lblIdentifiant.AutoSize = true;
            this.lblIdentifiant.Location = new System.Drawing.Point(200, 82);
            this.lblIdentifiant.Name = "lblIdentifiant";
            this.lblIdentifiant.Size = new System.Drawing.Size(63, 16);
            this.lblIdentifiant.TabIndex = 2;
            this.lblIdentifiant.Text = "Identifiant";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(200, 180);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Code reçu par email";
            // 
            // txtOtp
            // 
            this.txtOtp.Location = new System.Drawing.Point(360, 178);
            this.txtOtp.Name = "txtOtp";
            this.txtOtp.Size = new System.Drawing.Size(200, 22);
            this.txtOtp.TabIndex = 4;
            // 
            // txtNouveauMdp
            // 
            this.txtNouveauMdp.Location = new System.Drawing.Point(360, 228);
            this.txtNouveauMdp.Name = "txtNouveauMdp";
            this.txtNouveauMdp.PasswordChar = '*';
            this.txtNouveauMdp.Size = new System.Drawing.Size(200, 22);
            this.txtNouveauMdp.TabIndex = 5;
            // 
            // txtConfirmerMdp
            // 
            this.txtConfirmerMdp.Location = new System.Drawing.Point(360, 278);
            this.txtConfirmerMdp.Name = "txtConfirmerMdp";
            this.txtConfirmerMdp.PasswordChar = '*';
            this.txtConfirmerMdp.Size = new System.Drawing.Size(200, 22);
            this.txtConfirmerMdp.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(200, 230);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(147, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Nouveau mot de passe";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(200, 280);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(163, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Confirmer le mot de passe";
            // 
            // btnReinitialiser
            // 
            this.btnReinitialiser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnReinitialiser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReinitialiser.ForeColor = System.Drawing.Color.Black;
            this.btnReinitialiser.Location = new System.Drawing.Point(293, 340);
            this.btnReinitialiser.Name = "btnReinitialiser";
            this.btnReinitialiser.Size = new System.Drawing.Size(213, 30);
            this.btnReinitialiser.TabIndex = 9;
            this.btnReinitialiser.Text = "Réinitialiser";
            this.btnReinitialiser.UseVisualStyleBackColor = false;
            this.btnReinitialiser.Click += new System.EventHandler(this.btnReinitialiser_Click);
            // 
            // FormMotDePasseOublie
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.btnReinitialiser);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtConfirmerMdp);
            this.Controls.Add(this.txtNouveauMdp);
            this.Controls.Add(this.txtOtp);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblIdentifiant);
            this.Controls.Add(this.txtIdentifiant);
            this.Controls.Add(this.btnEnvoyerOtp);
            this.Name = "FormMotDePasseOublie";
            this.Text = "Mot de passe oublie";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnEnvoyerOtp;
        private System.Windows.Forms.TextBox txtIdentifiant;
        private System.Windows.Forms.Label lblIdentifiant;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtOtp;
        private System.Windows.Forms.TextBox txtNouveauMdp;
        private System.Windows.Forms.TextBox txtConfirmerMdp;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnReinitialiser;
    }
}

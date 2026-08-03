namespace AppGestionRecrutement
{
    partial class Form1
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

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.imageU = new System.Windows.Forms.PictureBox();
            this.imageL = new System.Windows.Forms.PictureBox();
            this.txtIdentifiant = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMotDePasse = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnSeConnecter = new System.Windows.Forms.Button();
            this.lnkMotDePasseOublie = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.imageU)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageL)).BeginInit();
            this.SuspendLayout();
            // 
            // imageU
            // 
            this.imageU.Location = new System.Drawing.Point(60, 150);
            this.imageU.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.imageU.Name = "imageU";
            this.imageU.Size = new System.Drawing.Size(131, 130);
            this.imageU.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imageU.TabIndex = 7;
            this.imageU.TabStop = false;
            // 
            // imageL
            // 
            this.imageL.Location = new System.Drawing.Point(427, 34);
            this.imageL.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.imageL.Name = "imageL";
            this.imageL.Size = new System.Drawing.Size(69, 70);
            this.imageL.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imageL.TabIndex = 8;
            this.imageL.TabStop = false;
            // 
            // txtIdentifiant
            // 
            this.txtIdentifiant.Location = new System.Drawing.Point(300, 165);
            this.txtIdentifiant.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtIdentifiant.Name = "txtIdentifiant";
            this.txtIdentifiant.Size = new System.Drawing.Size(325, 22);
            this.txtIdentifiant.TabIndex = 1;
            this.txtIdentifiant.TextChanged += new System.EventHandler(this.txtIdentifiant_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(300, 135);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 24);
            this.label1.TabIndex = 2;
            this.label1.Text = "Identifiant";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(300, 210);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 24);
            this.label2.TabIndex = 3;
            this.label2.Text = "Mot de passe";
            // 
            // txtMotDePasse
            // 
            this.txtMotDePasse.Location = new System.Drawing.Point(300, 240);
            this.txtMotDePasse.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMotDePasse.Name = "txtMotDePasse";
            this.txtMotDePasse.Size = new System.Drawing.Size(325, 22);
            this.txtMotDePasse.TabIndex = 4;
            this.txtMotDePasse.UseSystemPasswordChar = true;
            this.txtMotDePasse.TextChanged += new System.EventHandler(this.txtMotDePasse_TextChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.button1.FlatAppearance.BorderSize = 2;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.button1.Location = new System.Drawing.Point(300, 320);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(149, 39);
            this.button1.TabIndex = 5;
            this.button1.Text = "&Quitter";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnSeConnecter
            // 
            this.btnSeConnecter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnSeConnecter.FlatAppearance.BorderSize = 0;
            this.btnSeConnecter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeConnecter.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSeConnecter.ForeColor = System.Drawing.Color.Black;
            this.btnSeConnecter.Location = new System.Drawing.Point(469, 320);
            this.btnSeConnecter.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSeConnecter.Name = "btnSeConnecter";
            this.btnSeConnecter.Size = new System.Drawing.Size(155, 39);
            this.btnSeConnecter.TabIndex = 6;
            this.btnSeConnecter.Text = "Se connecter";
            this.btnSeConnecter.UseVisualStyleBackColor = false;
            this.btnSeConnecter.Click += new System.EventHandler(this.btnSeConnecter_Click);
            // 
            // lnkMotDePasseOublie
            // 
            this.lnkMotDePasseOublie.AutoSize = true;
            this.lnkMotDePasseOublie.Location = new System.Drawing.Point(495, 394);
            this.lnkMotDePasseOublie.Name = "lnkMotDePasseOublie";
            this.lnkMotDePasseOublie.Size = new System.Drawing.Size(139, 16);
            this.lnkMotDePasseOublie.TabIndex = 9;
            this.lnkMotDePasseOublie.TabStop = true;
            this.lnkMotDePasseOublie.Text = "Mot de passe oublié ?";
            this.lnkMotDePasseOublie.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkMotDePasseOublie_LinkClicked);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(825, 479);
            this.ControlBox = false;
            this.Controls.Add(this.lnkMotDePasseOublie);
            this.Controls.Add(this.imageL);
            this.Controls.Add(this.imageU);
            this.Controls.Add(this.btnSeConnecter);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtMotDePasse);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtIdentifiant);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Connexion";
            ((System.ComponentModel.ISupportInitialize)(this.imageU)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageL)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox imageU;
        private System.Windows.Forms.PictureBox imageL;
        private System.Windows.Forms.TextBox txtIdentifiant;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMotDePasse;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnSeConnecter;
        private System.Windows.Forms.LinkLabel lnkMotDePasseOublie;
    }
}
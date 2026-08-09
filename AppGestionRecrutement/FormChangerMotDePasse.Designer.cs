namespace AppGestionRecrutement
{
    partial class FormChangerMotDePasse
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
            this.lblInfo = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAncienMdp = new System.Windows.Forms.TextBox();
            this.txtNouveauMdp = new System.Windows.Forms.TextBox();
            this.txtConfirmerMdp = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnValider = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(200, 30);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(260, 16);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "Modifiez votre mot de passe ci-dessous.";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(200, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mot de passe actuel";
            // 
            // txtAncienMdp
            // 
            this.txtAncienMdp.Location = new System.Drawing.Point(360, 88);
            this.txtAncienMdp.Name = "txtAncienMdp";
            this.txtAncienMdp.PasswordChar = '*';
            this.txtAncienMdp.Size = new System.Drawing.Size(200, 22);
            this.txtAncienMdp.TabIndex = 2;
            // 
            // txtNouveauMdp
            // 
            this.txtNouveauMdp.Location = new System.Drawing.Point(360, 138);
            this.txtNouveauMdp.Name = "txtNouveauMdp";
            this.txtNouveauMdp.PasswordChar = '*';
            this.txtNouveauMdp.Size = new System.Drawing.Size(200, 22);
            this.txtNouveauMdp.TabIndex = 3;
            // 
            // txtConfirmerMdp
            // 
            this.txtConfirmerMdp.Location = new System.Drawing.Point(360, 188);
            this.txtConfirmerMdp.Name = "txtConfirmerMdp";
            this.txtConfirmerMdp.PasswordChar = '*';
            this.txtConfirmerMdp.Size = new System.Drawing.Size(200, 22);
            this.txtConfirmerMdp.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(200, 140);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(147, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Nouveau mot de passe";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(200, 190);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(163, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Confirmer le mot de passe";
            // 
            // btnValider
            // 
            this.btnValider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(165)))), ((int)(((byte)(32)))));
            this.btnValider.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnValider.ForeColor = System.Drawing.Color.Black;
            this.btnValider.Location = new System.Drawing.Point(340, 260);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(120, 35);
            this.btnValider.TabIndex = 7;
            this.btnValider.Text = "Valider";
            this.btnValider.UseVisualStyleBackColor = false;
            this.btnValider.Click += new System.EventHandler(this.btnValider_Click);
            // 
            // FormChangerMotDePasse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.btnValider);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtConfirmerMdp);
            this.Controls.Add(this.txtNouveauMdp);
            this.Controls.Add(this.txtAncienMdp);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblInfo);
            this.Name = "FormChangerMotDePasse";
            this.Text = "Changer votre mot de passe";
            this.Load += new System.EventHandler(this.FormChangerMotDePasse_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtAncienMdp;
        private System.Windows.Forms.TextBox txtNouveauMdp;
        private System.Windows.Forms.TextBox txtConfirmerMdp;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnValider;
    }
}

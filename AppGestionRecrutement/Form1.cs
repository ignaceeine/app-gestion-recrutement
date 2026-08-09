using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;
using AppGestionRecrutement.Utils;


namespace AppGestionRecrutement
{
    public partial class Form1 : Form
    {
        private bool _isLoggingOut;

        public Form1()
        {
            InitializeComponent();

            LoadIcons();
        }

        public void SetLoggingOut(bool isLoggingOut)
        {
            _isLoggingOut = isLoggingOut;
        }

        private void LoadIcons()
        {
            try
            {
                var iconPath = Path.Combine(Application.StartupPath, "Icons");
                if (Directory.Exists(iconPath))
                {
                    var lockIconPath = Path.Combine(iconPath, "lock_icon_130885.ico");
                    var userIconPath = Path.Combine(iconPath, "communitysupport_users_people_6236.ico");

                    if (File.Exists(lockIconPath))
                    {
                        this.imageL.Image = new Icon(lockIconPath).ToBitmap();
                    }
                    if (File.Exists(userIconPath))
                    {
                        this.imageU.Image = new Icon(userIconPath).ToBitmap();
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private async void btnSeConnecter_Click(object sender, EventArgs e)
        {
            var identifiant = txtIdentifiant.Text?.Trim();
            var motDePasse = txtMotDePasse.Text;

            if (string.IsNullOrEmpty(identifiant) || string.IsNullOrEmpty(motDePasse))
            {
                this.Activate();
                MessageBox.Show("Veuillez saisir l'identifiant et le mot de passe.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSeConnecter.Enabled = false;

            try
            {
                using (var ctx = new Model.BdRecrutementContext())
                {
                    var user = await ctx.utilisateurs
                        .AsNoTracking()
                        .FirstOrDefaultAsync(u => u.Identifiant == identifiant);

                    if (user != null && CryptApp.VerifyPassword(motDePasse, user.MotDePasse))
                    {
                        if (!user.EstActif)
                        {
                            this.Activate();
                            MessageBox.Show("Ce compte a été désactivé, contactez un administrateur.", "Compte désactivé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (user.DoitChangerMotDePasse)
                        {
                            var formChangement = new FormChangerMotDePasse(user, estObligatoire: true);
                            if (formChangement.ShowDialog() != DialogResult.OK)
                            {
                                return;
                            }
                        }

                        var mdi = new frmMDI(user, this);
                        this.Hide();
                        mdi.FormClosed += (s, args) =>
                        {
                            if (!_isLoggingOut)
                            {
                                this.Close();
                            }
                            _isLoggingOut = false;
                        };
                        mdi.Show();
                    }
                    else
                    {
                        this.Activate();
                        MessageBox.Show("Identifiant ou mot de passe incorrect.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                this.Activate();
                MessageBox.Show("Erreur lors de la connexion à la base de données : " + ex.ToString(), "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSeConnecter.Enabled = true;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void txtMotDePasse_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtIdentifiant_TextChanged(object sender, EventArgs e)
        {
            
        }

        
        private void lnkMotDePasseOublie_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var formOublie = new FormMotDePasseOublie();
            formOublie.ShowDialog();
        }
    }
}
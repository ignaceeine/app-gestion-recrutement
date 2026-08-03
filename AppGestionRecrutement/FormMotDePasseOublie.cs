using System;
using System.Linq;
using System.Windows.Forms;
using AppGestionRecrutement.Model;
using AppGestionRecrutement.Utils;

namespace AppGestionRecrutement
{
    public partial class FormMotDePasseOublie : Form
    {
        private Utilisateur _utilisateurCible;

        public FormMotDePasseOublie()
        {
            InitializeComponent();
            AfficherEtape1();
        }

        private void AfficherEtape1()
        {
            // Étape 1 visible
            lblIdentifiant.Visible = true;
            txtIdentifiant.Visible = true;
            btnEnvoyerOtp.Visible = true;

            // Étape 2 masquée
            txtOtp.Visible = false;
            txtNouveauMdp.Visible = false;
            txtConfirmerMdp.Visible = false;
            btnReinitialiser.Visible = false;

            // Masquer aussi les labels de l'étape 2 (adaptez les noms si différents)
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
        }

        private void AfficherEtape2()
        {
            lblIdentifiant.Visible = false;
            txtIdentifiant.Visible = false;
            btnEnvoyerOtp.Visible = false;

            txtOtp.Visible = true;
            txtNouveauMdp.Visible = true;
            txtConfirmerMdp.Visible = true;
            btnReinitialiser.Visible = true;

            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
        }

        private void btnEnvoyerOtp_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new BdRecrutementContext())
                {
                    _utilisateurCible = context.utilisateurs
                        .FirstOrDefault(u => u.Identifiant == txtIdentifiant.Text.Trim());

                    if (_utilisateurCible == null)
                    {
                        MessageBox.Show("Aucun compte trouvé avec cet identifiant.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!_utilisateurCible.EstActif)
                    {
                        MessageBox.Show("Ce compte est désactivé. Contactez un administrateur.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var otp = new Random().Next(100000, 999999).ToString();

                    var utilisateurDb = context.utilisateurs.Find(_utilisateurCible.Id);
                    utilisateurDb.OtpCode = otp;
                    utilisateurDb.OtpExpiration = DateTime.Now.AddMinutes(10);
                    context.SaveChanges();

                    EmailService.EnvoyerOtp(_utilisateurCible.Email, _utilisateurCible.NomPrenom, otp);
                }

                MessageBox.Show("Un code de vérification a été envoyé à votre adresse email.", "Code envoyé", MessageBoxButtons.OK, MessageBoxIcon.Information);

                AfficherEtape2();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'envoi du code : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReinitialiser_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new BdRecrutementContext())
                {
                    var utilisateurDb = context.utilisateurs.Find(_utilisateurCible.Id);

                    if (utilisateurDb.OtpCode != txtOtp.Text.Trim())
                    {
                        MessageBox.Show("Code de vérification incorrect.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (utilisateurDb.OtpExpiration == null || utilisateurDb.OtpExpiration < DateTime.Now)
                    {
                        MessageBox.Show("Ce code a expiré. Veuillez en demander un nouveau.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtNouveauMdp.Text) || txtNouveauMdp.Text.Length < 6)
                    {
                        MessageBox.Show("Le nouveau mot de passe doit contenir au moins 6 caractères.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (txtNouveauMdp.Text != txtConfirmerMdp.Text)
                    {
                        MessageBox.Show("Les mots de passe ne correspondent pas.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    utilisateurDb.MotDePasse = CryptApp.HashPassword(txtNouveauMdp.Text);
                    utilisateurDb.DoitChangerMotDePasse = false;
                    utilisateurDb.OtpCode = null;
                    utilisateurDb.OtpExpiration = null;
                    context.SaveChanges();
                }

                MessageBox.Show("Mot de passe réinitialisé avec succès. Vous pouvez vous reconnecter.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la réinitialisation : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
    }
}
using System;
using System.Windows.Forms;
using AppGestionRecrutement.Model;
using AppGestionRecrutement.Utils;

namespace AppGestionRecrutement
{
    public partial class FormChangerMotDePasse : Form
    {
        private readonly Utilisateur _utilisateur;
        private readonly bool _estObligatoire;

        public FormChangerMotDePasse(Utilisateur utilisateur, bool estObligatoire = false)
        {
            _utilisateur = utilisateur;
            _estObligatoire = estObligatoire;
            InitializeComponent();
        }

        private void FormChangerMotDePasse_Load(object sender, EventArgs e)
        {
            if (_estObligatoire)
            {
                lblInfo.Text = "Pour votre sécurité, vous devez changer votre mot de passe avant de continuer.";
                
            }
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CryptApp.VerifyPassword(txtAncienMdp.Text, _utilisateur.MotDePasse))
                {
                    MessageBox.Show("Mot de passe actuel incorrect.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                var nouveauHash = CryptApp.HashPassword(txtNouveauMdp.Text);

                using (var context = new BdRecrutementContext())
                {
                    var utilisateurDb = context.utilisateurs.Find(_utilisateur.Id);
                    utilisateurDb.MotDePasse = nouveauHash;
                    utilisateurDb.DoitChangerMotDePasse = false;
                    context.SaveChanges();

                    _utilisateur.MotDePasse = nouveauHash;
                    _utilisateur.DoitChangerMotDePasse = false;
                }

                MessageBox.Show("Mot de passe modifié avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
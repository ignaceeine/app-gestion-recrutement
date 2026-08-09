using System;
using System.Windows.Forms;
using AppGestionRecrutement.Model;

namespace AppGestionRecrutement
{
    public static class SessionManager
    {
        public static Utilisateur UtilisateurConnecte { get; set; }

        // Ouvre la bonne page d'accueil selon le rôle, et ferme le form de login
        public static void OuvrirPageAccueil(Utilisateur utilisateur, Form formLogin)
        {
            UtilisateurConnecte = utilisateur;

            switch (utilisateur.Role)
            {
                case Role.Administrateur:
                    new FormUtilisateursListe(utilisateur).Show();
                    break;
                case Role.Recruteur:
                    new FormOffresListe(utilisateur).Show();
                    break;
                case Role.DirectionRH:
                    new FormDemandesListe(utilisateur).Show();
                    break;
                case Role.ResponsableDeService:
                    new FormDemandeCreer(utilisateur).Show();
                    break;
                default:
                    MessageBox.Show("Rôle non reconnu.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            formLogin.Hide();
        }

        public static void Deconnecter(Form formActuel, Form loginForm = null)
        {
            var confirmation = MessageBox.Show(
                "Voulez-vous vraiment vous déconnecter ?",
                "Déconnexion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmation == DialogResult.Yes)
            {
                UtilisateurConnecte = null;

                if (loginForm is Form1 form1)
                {
                    form1.SetLoggingOut(true);
                }

                if (loginForm != null)
                {
                    loginForm.Show();
                }
                else
                {
                    new Form1().Show();
                }

                formActuel.Close();
            }
        }
    }
}
using System;
using System.Windows.Forms;
using AppGestionRecrutement.Model;

namespace AppGestionRecrutement
{
    public partial class Form2 : Form
    {
        private readonly Utilisateur _utilisateurConnecte;

        public Form2(Utilisateur utilisateurConnecte)
        {
            _utilisateurConnecte = utilisateurConnecte ?? throw new ArgumentNullException(nameof(utilisateurConnecte));
            InitializeComponent();
        }

        private void Form2_Load(object sender, System.EventArgs e)
        {
            lblUtilisateurConnecte.Text = $"Connecté en tant que : {_utilisateurConnecte.NomPrenom} ({_utilisateurConnecte.Role})";

            // Navigation conditionnelle selon le rôle
            btnOffresListe.Visible = _utilisateurConnecte.Role == Role.Recruteur;
            btnDemandeCreer.Visible = _utilisateurConnecte.Role == Role.ResponsableDeService;
            btnDemandesListe.Visible = _utilisateurConnecte.Role == Role.DirectionRH;
            btnUtilisateursListe.Visible = _utilisateurConnecte.Role == Role.Administrateur;
        }

        private void btnOffresListe_Click(object sender, EventArgs e)
        {
            try
            {
                var offresForm = new FormOffresListe(_utilisateurConnecte);
                offresForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ouverture de la liste des offres : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDemandeCreer_Click(object sender, EventArgs e)
        {
            try
            {
                var demandeForm = new FormDemandeCreer(_utilisateurConnecte);
                demandeForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ouverture du formulaire de demande : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDemandesListe_Click(object sender, EventArgs e)
        {
            try
            {
                var demandesForm = new FormDemandesListe(_utilisateurConnecte);
                demandesForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ouverture de la liste des demandes : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUtilisateursListe_Click(object sender, EventArgs e)
        {
            try
            {
                var utilisateursForm = new FormUtilisateursListe(_utilisateurConnecte);
                utilisateursForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ouverture de la gestion des utilisateurs : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
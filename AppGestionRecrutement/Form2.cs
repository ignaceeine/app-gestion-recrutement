using System;
using System.Linq;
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

            // Liste des demandes, uniquement pour le Responsable de Service
            dgvMesDemandes.Visible = _utilisateurConnecte.Role == Role.ResponsableDeService;

            if (_utilisateurConnecte.Role == Role.ResponsableDeService)
            {
                ChargerMesDemandes();
            }
        }

        private void ChargerMesDemandes()
        {
            try
            {
                using (var context = new BdRecrutementContext())
                {
                    var mesDemandes = context.demandesRecrutement
                        .Where(d => d.IdResponsable == _utilisateurConnecte.Id)
                        .OrderByDescending(d => d.DateDemande)
                        .Select(d => new
                        {
                            Objet = d.Objet,
                            Date = d.DateDemande,
                            Statut = d.Statut.ToString()
                        })
                        .ToList();

                    dgvMesDemandes.DataSource = mesDemandes;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des demandes : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOffresListe_Click(object sender, EventArgs e)
        {
            try
            {
                var offresForm = new FormOffresListe(_utilisateurConnecte);
                offresForm.MdiParent = this;
                offresForm.WindowState = FormWindowState.Maximized;
                offresForm.Show();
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
                dgvMesDemandes.Visible = false; // masquer pendant la saisie

                var demandeForm = new FormDemandeCreer(_utilisateurConnecte);
                demandeForm.MdiParent = this;
                demandeForm.WindowState = FormWindowState.Maximized;
                demandeForm.FormClosed += (s, args) =>
                {
                    ChargerMesDemandes();
                    dgvMesDemandes.Visible = true; // réafficher après fermeture
                };
                demandeForm.Show();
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
                demandesForm.MdiParent = this;
                demandesForm.WindowState = FormWindowState.Maximized;
                demandesForm.Show();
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
                utilisateursForm.MdiParent = this;
                utilisateursForm.WindowState = FormWindowState.Maximized;
                utilisateursForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ouverture de la gestion des utilisateurs : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            SessionManager.Deconnecter(this);
        }
    }
}
using System;
using System.Windows.Forms;
using AppGestionRecrutement.Model;

namespace AppGestionRecrutement
{
    public partial class frmMDI : Form
    {
        private readonly Utilisateur _utilisateurConnecte;
        private readonly Form1 _loginForm;

        public frmMDI(Utilisateur utilisateurConnecte, Form1 loginForm)
        {
            _utilisateurConnecte = utilisateurConnecte ?? throw new ArgumentNullException(nameof(utilisateurConnecte));
            _loginForm = loginForm ?? throw new ArgumentNullException(nameof(loginForm));
            InitializeComponent();
            this.IsMdiContainer = true;
            this.WindowState = FormWindowState.Maximized;

            // Masquer les menus selon le rôle
            AppliquerDroitsAcces();

            // Ouvrir le tableau de bord par défaut
            OuvrirTableauDeBord();
        }

        private void AppliquerDroitsAcces()
        {
            // Par défaut, masquer tous les menus spécifiques
            mnuOffres.Visible = false;
            mnuDemandeCreer.Visible = false;
            mnuDemandes.Visible = false;
            mnuUtilisateurs.Visible = false;

            // Afficher selon le rôle
            switch (_utilisateurConnecte.Role)
            {
                case Role.Recruteur:
                    mnuOffres.Visible = true;
                    break;
                case Role.ResponsableDeService:
                    mnuDemandeCreer.Visible = true;
                    break;
                case Role.DirectionRH:
                    mnuDemandes.Visible = true;
                    break;
                case Role.Administrateur:
                    mnuOffres.Visible = true;
                    mnuDemandeCreer.Visible = true;
                    mnuDemandes.Visible = true;
                    mnuUtilisateurs.Visible = true;
                    break;
            }
        }

        private void OuvrirTableauDeBord()
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }

            var dashboard = new Form2(_utilisateurConnecte)
            {
                MdiParent = this,
                WindowState = FormWindowState.Maximized
            };
            dashboard.Show();
        }

        private void mnuTableauDeBord_Click(object sender, EventArgs e)
        {
            OuvrirTableauDeBord();
        }

        private void mnuOffres_Click(object sender, EventArgs e)
        {
            OuvrirForm(typeof(FormOffresListe), "Gestion des offres");
        }

        private void mnuDemandeCreer_Click(object sender, EventArgs e)
        {
            OuvrirForm(typeof(FormDemandeCreer), "Demande d'ouverture de poste");
        }

        private void mnuDemandes_Click(object sender, EventArgs e)
        {
            OuvrirForm(typeof(FormDemandesListe), "Gestion des demandes");
        }

        private void mnuUtilisateurs_Click(object sender, EventArgs e)
        {
            OuvrirForm(typeof(FormUtilisateursListe), "Gestion des utilisateurs");
        }

        private void mnuDeconnexion_Click(object sender, EventArgs e)
        {
            SessionManager.Deconnecter(this, _loginForm);
        }

        private void mnuQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private bool AAcces(Type formType)
        {
            if (formType == typeof(FormOffresListe))
                return _utilisateurConnecte.Role == Role.Recruteur || _utilisateurConnecte.Role == Role.Administrateur;
            if (formType == typeof(FormDemandeCreer))
                return _utilisateurConnecte.Role == Role.ResponsableDeService || _utilisateurConnecte.Role == Role.Administrateur;
            if (formType == typeof(FormDemandesListe))
                return _utilisateurConnecte.Role == Role.DirectionRH || _utilisateurConnecte.Role == Role.Administrateur || _utilisateurConnecte.Role == Role.ResponsableDeService;
            if (formType == typeof(FormUtilisateursListe))
                return _utilisateurConnecte.Role == Role.Administrateur;
            return true;
        }

        private void OuvrirForm(Type formType, string titre)
        {
            if (!AAcces(formType))
            {
                MessageBox.Show("Vous n'avez pas les droits pour accéder à cette section.", "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Vérifier si le formulaire est déjà ouvert
            foreach (Form child in this.MdiChildren)
            {
                if (child.GetType() == formType)
                {
                    child.Activate();
                    child.WindowState = FormWindowState.Maximized;
                    return;
                }
            }

            try
            {
                Form form;
                // Certains formulaires nécessitent un paramètre utilisateur
                if (formType == typeof(FormRapportOffres))
                {
                    form = new FormRapportOffres();
                }
                else if (formType == typeof(FormRapportDemandes))
                {
                    form = new FormRapportDemandes();
                }
                else
                {
                    form = Activator.CreateInstance(formType, _utilisateurConnecte) as Form;
                }

                if (form != null)
                {
                    form.MdiParent = this;
                    form.Text = titre;
                    form.WindowState = FormWindowState.Maximized;
                    form.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ouverture du formulaire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmMDI_Load(object sender, EventArgs e)
        {
            this.Text = $"Gestion de Recrutement - {_utilisateurConnecte.NomPrenom} ({_utilisateurConnecte.Role})";
        }

        private System.Windows.Forms.ToolStripSeparator mnuSep3;
        private System.Windows.Forms.ToolStripMenuItem mnuDeconnexion;
    }
}

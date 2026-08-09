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

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                lblUtilisateurConnecte.Text = $"Connecté en tant que : {_utilisateurConnecte.NomPrenom} ({_utilisateurConnecte.Role})";

                bool peutVoirDemandes = _utilisateurConnecte.Role == Role.ResponsableDeService ||
                                        _utilisateurConnecte.Role == Role.Administrateur;
                dgvMesDemandes.Visible = peutVoirDemandes;

                if (peutVoirDemandes)
                {
                    ChargerMesDemandes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement du tableau de bord.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerMesDemandes()
        {
            try
            {
                using (var context = new BdRecrutementContext())
                {
                    IQueryable<DemandeRecrutement> query = context.demandesRecrutement;

                    if (_utilisateurConnecte.Role != Role.Administrateur)
                    {
                        query = query.Where(d => d.IdResponsable == _utilisateurConnecte.Id);
                    }

                    var mesDemandes = query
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
                MessageBox.Show("Erreur lors du chargement des demandes.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

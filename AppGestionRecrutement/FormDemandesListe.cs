using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity;
using AppGestionRecrutement.Model;

namespace AppGestionRecrutement
{
    public partial class FormDemandesListe : Form
    {
        private readonly Utilisateur _utilisateurConnecte;

        public FormDemandesListe(Utilisateur utilisateurConnecte)
        {
            _utilisateurConnecte = utilisateurConnecte ?? throw new ArgumentNullException(nameof(utilisateurConnecte));
            InitializeComponent();
        }

        private void FormDemandesListe_Load(object sender, EventArgs e)
        {
            try
            {
                cmbStatut.Items.AddRange(new object[] { "Toutes", "EnAttente", "Approuvee", "Rejetee" });
                cmbStatut.SelectedIndex = 0;
                ChargerDemandes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des demandes : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerDemandes()
        {
            using (var db = new BdRecrutementContext())
            {
                IQueryable<DemandeRecrutement> query = db.demandesRecrutement.Include(d => d.Responsable);

                if (cmbStatut.SelectedIndex > 0)
                {
                    var statutFiltre = (StatutDemande)cmbStatut.SelectedIndex - 1;
                    query = query.Where(d => d.Statut == statutFiltre);
                }

                var demandesBrutes = query.ToList();

                var demandes = demandesBrutes
                    .Select(d => new
                    {
                        d.IdDemande,
                        d.Objet,
                        d.Justification,
                        Statut = d.Statut.ToString(),
                        DateDemande = d.DateDemande.ToString("dd/MM/yyyy"),
                        Demandeur = d.Responsable != null ? d.Responsable.NomPrenom : string.Empty
                    })
                    .ToList();

                dataGridView1.DataSource = demandes;
                btnApprouver.Enabled = false;
                btnRejeter.Enabled = false;
            }
        }

        private void cmbStatut_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ChargerDemandes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du filtrage : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnApprouver_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner une demande à approuver.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int idDemande = (int)dataGridView1.CurrentRow.Cells["IdDemande"].Value;
                using (var db = new BdRecrutementContext())
                {
                    var demande = db.demandesRecrutement.Find(idDemande);
                    if (demande != null && demande.Statut == StatutDemande.EnAttente)
                    {
                        demande.Statut = StatutDemande.Approuvee;
                        db.SaveChanges();
                        ChargerDemandes();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'approbation : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRejeter_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner une demande à rejeter.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int idDemande = (int)dataGridView1.CurrentRow.Cells["IdDemande"].Value;
                using (var db = new BdRecrutementContext())
                {
                    var demande = db.demandesRecrutement.Find(idDemande);
                    if (demande != null && demande.Statut == StatutDemande.EnAttente)
                    {
                        demande.Statut = StatutDemande.Rejetee;
                        db.SaveChanges();
                        ChargerDemandes();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du rejet : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRapport_Click(object sender, EventArgs e)
        {
            try
            {
                var rapportForm = new FormRapportDemandes();
                rapportForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ouverture du rapport : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var statutCell = dataGridView1.CurrentRow.Cells["Statut"].Value;
                if (statutCell != null && statutCell.ToString() == "EnAttente")
                {
                    btnApprouver.Enabled = true;
                    btnRejeter.Enabled = true;
                }
                else
                {
                    btnApprouver.Enabled = false;
                    btnRejeter.Enabled = false;
                }
            }
        }

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            SessionManager.Deconnecter(this);
        }
    }
}

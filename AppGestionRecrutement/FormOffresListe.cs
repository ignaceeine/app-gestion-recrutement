using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AppGestionRecrutement.Model;

namespace AppGestionRecrutement
{
    public partial class FormOffresListe : Form
    {
        private readonly Utilisateur _utilisateurConnecte;

        public FormOffresListe(Utilisateur utilisateurConnecte)
        {
            _utilisateurConnecte = utilisateurConnecte ?? throw new ArgumentNullException(nameof(utilisateurConnecte));
            InitializeComponent();
        }

        private void FormOffresListe_Load(object sender, EventArgs e)
        {
            try
            {
                AppliquerDroits();
                ChargerOffres();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des offres : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AppliquerDroits()
        {
            // TODO : plus tard, un recruteur ne devrait voir/modifier que ses propres offres, à discuter
            if (_utilisateurConnecte.Role == Role.Candidat)
            {
                btnNouvelleOffre.Enabled = false;
                btnModifier.Enabled = false;
                btnPublier.Enabled = false;
                btnArchiver.Enabled = false;
            }
        }

        private void ChargerOffres()
        {
            using (var db = new BdRecrutementContext())
            {
                var offresBrutes = db.offresEmploi.ToList();

                var offres = offresBrutes
                    .Select(o => new
                    {
                        o.Id,
                        o.Titre,
                        TypeContrat = o.TypeContrat.ToString(),
                        Statut = o.Statut.ToString(),
                        o.Departement,
                        DateCreation = o.DateCreation.ToString("dd/MM/yyyy"),
                        DatePublication = o.DatePublication.HasValue ? o.DatePublication.Value.ToString("dd/MM/yyyy") : string.Empty
                    })
                    .ToList();

                dataGridView1.DataSource = offres;
            }
        }

        private void btnRapport_Click(object sender, EventArgs e)
        {
            try
            {
                var rapportForm = new FormRapportOffres();
                rapportForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ouverture du rapport : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            try
            {
                ChargerOffres();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'actualisation : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNouvelleOffre_Click(object sender, EventArgs e)
        {
            try
            {
                var editForm = new FormOffreEdit(_utilisateurConnecte);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    ChargerOffres();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la création de l'offre : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner une offre à modifier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int idOffre = (int)dataGridView1.CurrentRow.Cells["Id"].Value;
                var editForm = new FormOffreEdit(_utilisateurConnecte, idOffre);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    ChargerOffres();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification de l'offre : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPublier_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner une offre à publier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int idOffre = (int)dataGridView1.CurrentRow.Cells["Id"].Value;
                using (var db = new BdRecrutementContext())
                {
                    var offre = db.offresEmploi.Find(idOffre);
                    if (offre != null)
                    {
                        offre.Statut = StatutOffre.Publiee;
                        offre.DatePublication = DateTime.Now;
                        db.SaveChanges();
                        ChargerOffres();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la publication : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnArchiver_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner une offre à archiver.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int idOffre = (int)dataGridView1.CurrentRow.Cells["Id"].Value;
                using (var db = new BdRecrutementContext())
                {
                    var offre = db.offresEmploi.Find(idOffre);
                    if (offre != null)
                    {
                        offre.Statut = StatutOffre.Archivee;
                        db.SaveChanges();
                        ChargerOffres();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'archivage : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            SessionManager.Deconnecter(this);
        }
    }
}

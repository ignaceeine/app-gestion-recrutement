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
    public partial class FormUtilisateursListe : Form
    {
        private readonly Utilisateur _utilisateurConnecte;

        public FormUtilisateursListe(Utilisateur utilisateurConnecte)
        {
            _utilisateurConnecte = utilisateurConnecte ?? throw new ArgumentNullException(nameof(utilisateurConnecte));
            InitializeComponent();
        }

        private void FormUtilisateursListe_Load(object sender, EventArgs e)
        {
            try
            {
                ChargerUtilisateurs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des utilisateurs : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerUtilisateurs()
        {
            using (var db = new BdRecrutementContext())
            {
                var utilisateurs = db.utilisateurs
                    .Select(u => new
                    {
                        u.Id,
                        u.NomPrenom,
                        u.Identifiant,
                        u.Email,
                        Role = u.Role.ToString(),
                        Statut = u.EstActif ? "Actif" : "Inactif"
                    })
                    .ToList();

                dataGridView1.DataSource = utilisateurs;
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            try
            {
                var editForm = new FormUtilisateurEdit();
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    ChargerUtilisateurs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur à modifier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int idUtilisateur = (int)dataGridView1.CurrentRow.Cells["Id"].Value;
                var editForm = new FormUtilisateurEdit(idUtilisateur);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    ChargerUtilisateurs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActiverDesactiver_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int idUtilisateur = (int)dataGridView1.CurrentRow.Cells["Id"].Value;
                using (var db = new BdRecrutementContext())
                {
                    var utilisateur = db.utilisateurs.Find(idUtilisateur);
                    if (utilisateur != null)
                    {
                        utilisateur.EstActif = !utilisateur.EstActif;
                        db.SaveChanges();
                        ChargerUtilisateurs();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification du statut : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            SessionManager.Deconnecter(this);
        }
    }
    
}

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
    public partial class FormDemandeCreer : Form
    {
        private readonly Utilisateur _utilisateurConnecte;

        public FormDemandeCreer(Utilisateur utilisateurConnecte)
        {
            _utilisateurConnecte = utilisateurConnecte ?? throw new ArgumentNullException(nameof(utilisateurConnecte));
            InitializeComponent();
        }

        private void FormDemandeCreer_Load(object sender, EventArgs e)
        {
        }

        private void btnEnvoyer_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtObjet.Text) || string.IsNullOrWhiteSpace(txtJustification.Text))
                {
                    MessageBox.Show("L'objet et la justification sont obligatoires.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var db = new BdRecrutementContext())
                {
                    var demande = new DemandeRecrutement
                    {
                        DateDemande = DateTime.Now,
                        Objet = txtObjet.Text.Trim(),
                        Justification = txtJustification.Text.Trim(),
                        Statut = StatutDemande.EnAttente,
                        IdResponsable = _utilisateurConnecte.Id
                    };

                    db.demandesRecrutement.Add(demande);
                    db.SaveChanges();
                }

                MessageBox.Show("Demande envoyée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'envoi de la demande : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            SessionManager.Deconnecter(this);
        }
    }
}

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
    public partial class FormOffreEdit : Form
    {
        private readonly Utilisateur _utilisateurConnecte;
        private readonly int? _idOffre;
        private OffreEmploi _offre;

        public FormOffreEdit(Utilisateur utilisateurConnecte)
        {
            _utilisateurConnecte = utilisateurConnecte ?? throw new ArgumentNullException(nameof(utilisateurConnecte));
            _idOffre = null;
            _offre = new OffreEmploi
            {
                DateCreation = DateTime.Now,
                IdRecruteur = _utilisateurConnecte.Id,
                Statut = StatutOffre.Brouillon
            };
            InitializeComponent();
        }

        public FormOffreEdit(Utilisateur utilisateurConnecte, int idOffre)
        {
            _utilisateurConnecte = utilisateurConnecte ?? throw new ArgumentNullException(nameof(utilisateurConnecte));
            _idOffre = idOffre;
            InitializeComponent();
        }

        private void FormOffreEdit_Load(object sender, EventArgs e)
        {
            try
            {
                cmbTypeContrat.Items.AddRange(Enum.GetValues(typeof(TypeContrat)).Cast<object>().ToArray());
                cmbTypeContrat.SelectedIndex = 0;

                if (_idOffre.HasValue)
                {
                    using (var db = new BdRecrutementContext())
                    {
                        _offre = db.offresEmploi.Find(_idOffre.Value);
                        if (_offre != null)
                        {
                            txtTitre.Text = _offre.Titre;
                            txtDescription.Text = _offre.Description;
                            cmbTypeContrat.SelectedItem = _offre.TypeContrat;
                            txtDepartement.Text = _offre.Departement;
                            dtpDateCreation.Value = _offre.DateCreation;
                            dtpDatePublication.Value = _offre.DatePublication ?? DateTime.Now;
                        }
                    }
                }
                else
                {
                    dtpDateCreation.Value = _offre.DateCreation;
                    dtpDatePublication.Value = DateTime.Now;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitre.Text) || string.IsNullOrWhiteSpace(txtDescription.Text))
                {
                    MessageBox.Show("Le titre et la description sont obligatoires.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _offre.Titre = txtTitre.Text.Trim();
                _offre.Description = txtDescription.Text.Trim();
                _offre.TypeContrat = (TypeContrat)cmbTypeContrat.SelectedItem;
                _offre.Departement = txtDepartement.Text.Trim();
                _offre.DateCreation = dtpDateCreation.Value;
                _offre.DatePublication = dtpDatePublication.Value;

                if (!_idOffre.HasValue)
                {
                    _offre.IdRecruteur = _utilisateurConnecte.Id;
                }

                using (var db = new BdRecrutementContext())
                {
                    if (_idOffre.HasValue)
                    {
                        db.Entry(_offre).State = System.Data.Entity.EntityState.Modified;
                    }
                    else
                    {
                        db.offresEmploi.Add(_offre);
                    }
                    db.SaveChanges();
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

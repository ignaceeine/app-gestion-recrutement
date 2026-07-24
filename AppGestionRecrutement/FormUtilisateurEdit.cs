using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AppGestionRecrutement.Model;
using AppGestionRecrutement.Utils;

namespace AppGestionRecrutement
{
    public partial class FormUtilisateurEdit : Form
    {
        private readonly int? _idUtilisateur;
        private Utilisateur _utilisateur;

        public FormUtilisateurEdit()
        {
            _idUtilisateur = null;
            _utilisateur = new Utilisateur
            {
                Role = Role.Recruteur,
                EstActif = true
            };
            InitializeComponent();
        }

        public FormUtilisateurEdit(int idUtilisateur)
        {
            _idUtilisateur = idUtilisateur;
            InitializeComponent();
        }

        private void FormUtilisateurEdit_Load(object sender, EventArgs e)
        {
            try
            {
                cmbRole.Items.AddRange(Enum.GetValues(typeof(Role)).Cast<object>().ToArray());
                cmbRole.SelectedIndex = 0;

                if (_idUtilisateur.HasValue)
                {
                    using (var db = new BdRecrutementContext())
                    {
                        _utilisateur = db.utilisateurs.Find(_idUtilisateur.Value);
                        if (_utilisateur != null)
                        {
                            txtNomPrenom.Text = _utilisateur.NomPrenom;
                            txtTel.Text = _utilisateur.Tel;
                            txtEmail.Text = _utilisateur.Email;
                            dtpDateNaissance.Value = _utilisateur.DateNaissance;
                            txtIdentifiant.Text = _utilisateur.Identifiant;
                            txtMotDePasse.Text = String.Empty;
                            //txtMotDePasse.Text = _utilisateur.MotDePasse;
                            cmbRole.SelectedItem = _utilisateur.Role;
                            chkEstActif.Checked = _utilisateur.EstActif;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            bool isCreation = !_idUtilisateur.HasValue;

            try
            {
                if (string.IsNullOrWhiteSpace(txtNomPrenom.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    string.IsNullOrWhiteSpace(txtIdentifiant.Text) || string.IsNullOrWhiteSpace(txtMotDePasse.Text))
                {
                    MessageBox.Show("Veuillez remplir tous les champs obligatoires.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _utilisateur.NomPrenom = txtNomPrenom.Text.Trim();
                _utilisateur.Tel = txtTel.Text.Trim();
                _utilisateur.Email = txtEmail.Text.Trim();
                _utilisateur.DateNaissance = dtpDateNaissance.Value;
                _utilisateur.Identifiant = txtIdentifiant.Text.Trim();
                if (!string.IsNullOrWhiteSpace(txtMotDePasse.Text))
                {
                    // Si un nouveau mot de passe est saisi (création ou modification) on le hache
                    _utilisateur.MotDePasse = CryptApp.HashPassword(txtMotDePasse.Text.Trim());
                }
                //_utilisateur.MotDePasse = txtMotDePasse.Text.Trim();
                _utilisateur.Role = (Role)cmbRole.SelectedItem;
                _utilisateur.EstActif = chkEstActif.Checked;

                using (var db = new BdRecrutementContext())
                {
                    if (_idUtilisateur.HasValue)
                    {
                        db.Entry(_utilisateur).State = System.Data.Entity.EntityState.Modified;
                    }
                    else
                    {
                        db.utilisateurs.Add(_utilisateur);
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

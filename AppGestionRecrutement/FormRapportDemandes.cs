using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AppGestionRecrutement.Model;
using AppGestionRecrutement.Reports;
using Microsoft.Reporting.WinForms;

namespace AppGestionRecrutement
{
    public partial class FormRapportDemandes : Form
    {
        public FormRapportDemandes()
        {
            InitializeComponent();
        }

        private void FormRapportDemandes_Load(object sender, EventArgs e)
        {
            try
            {
                cmbStatut.Items.AddRange(new object[] { "Toutes", "EnAttente", "Approuvee", "Rejetee" });
                cmbStatut.SelectedIndex = 0;

                ChargerRapport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement du rapport : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbStatut_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ChargerRapport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du filtrage du rapport : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerRapport()
        {
            using (var db = new BdRecrutementContext())
            {
                StatutDemande? filtre = null;

                if (cmbStatut.SelectedIndex > 0)
                {
                    filtre = (StatutDemande)cmbStatut.SelectedIndex - 1;
                }

                var table = DemandeReportData.GetTableDemandes(db, filtre);

                var reportPath = System.IO.Path.Combine(Application.StartupPath, "Reports", "RapportDemandes.rdlc");
                reportViewer1.LocalReport.ReportPath = reportPath;

                var dataSource = new ReportDataSource("DataSetDemandes", table);
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(dataSource);
                reportViewer1.RefreshReport();
            }
        }
    }
}

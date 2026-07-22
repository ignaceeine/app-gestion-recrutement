using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AppGestionRecrutement.Model;

namespace AppGestionRecrutement.Reports
{
    public static class DemandeReportData
    {
        public static DataTable GetTableDemandes(BdRecrutementContext db, StatutDemande? filtreStatut = null)
        {
            var table = new DataTable();

            table.Columns.Add("IdDemande", typeof(int));
            table.Columns.Add("Objet", typeof(string));
            table.Columns.Add("Justification", typeof(string));
            table.Columns.Add("Statut", typeof(string));
            table.Columns.Add("DateDemande", typeof(DateTime));
            table.Columns.Add("Demandeur", typeof(string));

            IQueryable<DemandeRecrutement> query = db.demandesRecrutement;

            if (filtreStatut.HasValue)
            {
                query = query.Where(d => d.Statut == filtreStatut.Value);
            }

            var demandes = query.ToList();

            foreach (var d in demandes)
            {
                table.Rows.Add(
                    d.IdDemande,
                    d.Objet,
                    d.Justification,
                    d.Statut.ToString(),
                    d.DateDemande,
                    d.Responsable != null ? d.Responsable.NomPrenom : string.Empty
                );
            }

            return table;
        }
    }
}

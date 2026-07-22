using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AppGestionRecrutement.Model;

namespace AppGestionRecrutement.Reports
{
    public static class OffreReportData
    {
        public static DataTable GetTableOffres(BdRecrutementContext db, StatutOffre? filtreStatut = null)
        {
            var table = new DataTable();

            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Titre", typeof(string));
            table.Columns.Add("TypeContrat", typeof(string));
            table.Columns.Add("Statut", typeof(string));
            table.Columns.Add("Departement", typeof(string));
            table.Columns.Add("DateCreation", typeof(DateTime));
            table.Columns.Add("DatePublication", typeof(DateTime));

            IQueryable<OffreEmploi> query = db.offresEmploi;

            if (filtreStatut.HasValue)
            {
                query = query.Where(o => o.Statut == filtreStatut.Value);
            }

            var offres = query.ToList();

            foreach (var o in offres)
            {
                table.Rows.Add(
                    o.Id,
                    o.Titre,
                    o.TypeContrat.ToString(),
                    o.Statut.ToString(),
                    o.Departement ?? string.Empty,
                    o.DateCreation,
                    (object)o.DatePublication ?? DBNull.Value
                );
            }

            return table;
        }
    }
}

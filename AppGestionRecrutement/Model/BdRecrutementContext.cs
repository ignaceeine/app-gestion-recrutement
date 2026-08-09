using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestionRecrutement.Model
{
    public class BdRecrutementContext:DbContext
    {
        public BdRecrutementContext() : base("connBdRecrutement") { }

        public DbSet<Personne> personnes {  get; set; }

        public DbSet<Utilisateur> utilisateurs { get; set; }

        public DbSet<DemandeRecrutement> demandesRecrutement { get; set; }

        public DbSet<OffreEmploi> offresEmploi { get; set; }
    }
}

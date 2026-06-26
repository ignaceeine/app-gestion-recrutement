using MySql.Data.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestionRecrutement.Model
{
    [DbConfigurationType(typeof(MySqlEFConfiguration))]
    public class BdRecrutementContext:DbContext
    {
        public BdRecrutementContext():base("connBdRecrutement") { }

        public DbSet<Personne> personnes {  get; set; }

        public DbSet<Utilisateur> utilisateurs { get; set; }

        public DbSet<Manager> managers { get; set; }

        public DbSet<DemandeRecrutement> demandesRecrutement { get; set; }
    }
}

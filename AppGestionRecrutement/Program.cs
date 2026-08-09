using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using AppGestionRecrutement.Migrations;
using AppGestionRecrutement.Model;
using AppGestionRecrutement.Utils;

namespace AppGestionRecrutement
{
    internal static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Database.SetInitializer(
                new MigrateDatabaseToLatestVersion<BdRecrutementContext, Configuration>());

            InitialiserAdmin();

            Application.Run(new Form1());
        }

        private static void InitialiserAdmin()
        {
            try
            {
                using (var context = new BdRecrutementContext())
                {
                    var admin = context.utilisateurs.FirstOrDefault(u => u.Identifiant == "admin");

                    if (admin == null)
                    {
                        admin = new Utilisateur
                        {
                            NomPrenom = "Administrateur",
                            Tel = "770000000",
                            Email = "admin@gest.com",
                            DateNaissance = new DateTime(2000, 1, 1),
                            Identifiant = "admin",
                            MotDePasse = CryptApp.HashPassword("admin123"),
                            Role = Role.Administrateur,
                            EstActif = true,
                            DoitChangerMotDePasse = true
                        };

                        context.utilisateurs.Add(admin);
                    }
                    else if (!CryptApp.VerifyPassword("admin123", admin.MotDePasse))
                    {
                        admin.MotDePasse = CryptApp.HashPassword("admin123");
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'initialisation de l'admin : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

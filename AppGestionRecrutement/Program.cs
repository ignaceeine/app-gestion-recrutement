using System;
using System.Linq;
using System.Windows.Forms;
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

            InitialiserAdmin();

            Application.Run(new Form1());
        }

        private static void InitialiserAdmin()
        {
            try
            {
                using (var context = new BdRecrutementContext())
                {
                    bool adminExiste = context.utilisateurs.Any(u => u.Identifiant == "admin");

                    if (!adminExiste)
                    {
                        var admin = new Utilisateur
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
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'initialisation de l'admin : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestionRecrutement.Model
{
    public class Utilisateur:Personne
    {
        
        [MaxLength(20)]
        public string Identifiant { get; set; }

        [MaxLength(255)]
        public string MotDePasse { get; set; }

        [Required]
        public Role Role { get; set; }

        public bool EstActif { get; set; } = true;


        // Nouveau : forcer le changement de mot de passe à la 1ère connexion
        public bool DoitChangerMotDePasse { get; set; } = true;

        // Nouveau : pour le flux "mot de passe oublié"
        [MaxLength(10)]
        public string OtpCode { get; set; }

        public DateTime? OtpExpiration { get; set; }

    }
}

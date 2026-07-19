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

    }
}

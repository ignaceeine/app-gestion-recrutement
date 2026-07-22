using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestionRecrutement.Model
{
    public enum StatutDemande
    {
        EnAttente,
        Approuvee,
        Rejetee
    }

    public class DemandeRecrutement
    {
        [Key]
        public int IdDemande { get; set; }

        [Required]
        public DateTime DateDemande { get; set; }

        [MaxLength(80), Required]
        public string Objet { get; set; }

        [MaxLength(3000), Required]
        public string Justification { get; set; }

        [Required]
        public StatutDemande Statut { get; set; }

        public int IdResponsable { get; set; }

        [ForeignKey("IdResponsable")]
        public Utilisateur Responsable { get; set; }
    }
}

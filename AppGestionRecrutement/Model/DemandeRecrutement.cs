using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestionRecrutement.Model
{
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

        [MaxLength(20)]
        public string Statut { get; set; }

        public int IdManager { get; set; }

        [ForeignKey("IdManager")]
        public Manager Manager { get; set; }
    }
}

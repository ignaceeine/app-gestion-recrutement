using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestionRecrutement.Model
{
    public enum TypeContrat
    {
        CDI,
        CDD,
        Stage,
        Freelance
    }

    public enum StatutOffre
    {
        Brouillon,
        Publiee,
        Archivee,
        Pourvue
    }

    public class OffreEmploi
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(150), Required]
        public string Titre { get; set; }

        [MaxLength(3000), Required]
        public string Description { get; set; }

        [Required]
        public TypeContrat TypeContrat { get; set; }

        [Required]
        public StatutOffre Statut { get; set; }

        [MaxLength(100)]
        public string Departement { get; set; }

        public DateTime? DatePublication { get; set; }

        [Required]
        public DateTime DateCreation { get; set; }

        public int IdRecruteur { get; set; }

        [ForeignKey("IdRecruteur")]
        public Utilisateur Recruteur { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestionRecrutement.Model
{
    public class Personne
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(180), Required]
        public string NomPrenom { get; set;  }

        [MaxLength(20), Required]
        public string Tel { get; set; }

        [MaxLength(80), Required, DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required]
        public DateTime DateNaissance { get; set; }
    }
}

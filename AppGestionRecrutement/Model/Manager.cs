using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestionRecrutement.Model
{
    public class Manager: Utilisateur
    {
        [MaxLength(20)]
        public string Titre { get; set; }

    }
}

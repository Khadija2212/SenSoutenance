using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppSenSoutenance.Models
{
   public class ChefDepartement
    {
        public int? IdDepartement { get; set; }
        [ForeignKey("Departement")]
        public virtual Departement Departement { get; set; }
        public virtual ICollection<Professeur>Professeurs { get; set; }
    }
}

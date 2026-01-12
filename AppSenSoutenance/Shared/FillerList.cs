using AppSenSoutenance.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppSenSoutenance.Shared
{
    public class FillerList
    {
        bdsensoutenanceContext db = new bdsensoutenanceContext();
        /// <summary>
        /// Remplir la liste des années académiques
        /// </summary>
        /// <returns></returns>
        public List<ListItem> fillAnneeAcademique()
        {
            List<ListItem> Lalist = new List<ListItem>();
            var liste = db.AnneeAcademiques.ToList();
            Lalist.Add(new ListItem
            {
                Value = null,
                Text = "Sélectionner "
            }
            );
            foreach (var t in liste)
            {
                var item = new ListItem
                {
                    Value = t.AnneeAcademiqueVal.ToString(),
                    Text = t.LibelleAnneAcademique.ToString()
                };
                Lalist.Add(item);

            }
            return Lalist;



        }
    }
}


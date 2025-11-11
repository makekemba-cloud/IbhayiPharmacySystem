using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Models.PharmacyManager
{
    public class ActiveIngredient
    {
        public int ActiveIngredientID { get; set; }

        [Required(ErrorMessage = "Ingredient name is required")]
        public string Name { get; set; }

        public int IsDeleted { get; set; }
    }
}

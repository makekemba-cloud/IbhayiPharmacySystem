using System.ComponentModel.DataAnnotations;

namespace IbhayiPharmacy.Models
{
    public class ActiveIngredient
    {
        public int ActiveIngredientID { get; set; }

        [Required]
        public string Name { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<CustomerAllergy> CustomerAllergies { get; set; }
    }

}

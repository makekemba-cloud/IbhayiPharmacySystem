namespace IbhayiPharmacy.Models
{
    public class CustomerAllergy
    {
        public int CustomerAllergyID { get; set; }

        // Foreign Keys
        public int CustomerID { get; set; }
        public CustomerProfile CustomerProfile { get; set; }

        public int ActiveIngredientID { get; set; }
        public ActiveIngredient ActiveIngredient { get; set; }

        public bool IsActive { get; set; } = true;
    }

}

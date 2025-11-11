namespace IbhayiPharmacy.Data.Models.Customer.ViewModels
{
    public class CustomerAllergyViewModel
    {
        public int CustomerAllergyID { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName {  get; set; }
        public int ActiveIngredientID { get; set; }
        public string Ingredient { get; set; }
    }
}
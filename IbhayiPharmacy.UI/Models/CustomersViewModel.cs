using IbhayiPharmacy.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IbhayiPharmacy.UI.Models
{
    public class CustomersViewModel
    {
        public CustomerProfile CustomerProfile { get; set; }

        public List<int> SelectedAllergyIDs { get; set; }

        public IEnumerable<SelectListItem> ActiveIngredients { get; set; }
    }
}

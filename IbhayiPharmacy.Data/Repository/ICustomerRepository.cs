using System.Collections.Generic;
using System.Threading.Tasks;
using IbhayiPharmacy.Data.Models;
using IbhayiPharmacy.Data.Models.Customer;
using IbhayiPharmacy.Data.Models.Customer.ViewModels;

namespace IbhayiPharmacy.Data.Repository
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<ActiveIngredient>> GetActiveIngredients();
        Task<IEnumerable<CustomerAllergyViewModel>> GetAllergyByCustomerId(int customerId);
        Task<bool> AddCustomerAllergy(int customerId, int ingredientId);

        Task<bool> AddCustomer(CustomerViewModel customer);
        Task<int> GetCustomerIdByEmail(string email);

        Task<IEnumerable<DoctorViewModel>> GetDoctors();
        Task<IEnumerable<PharmacistViewModel>> GetPharmacists();
        Task<string> GetUserFullName(int id);
     
        Task<Customer> UpdateCustomer(Customer customer);
        Task<bool> ChangePassword(int userId, string password);

        Task<CustomerViewModel> GetCustomerByID(int customerID);

        Task<DashboardViewModel> GetDashboardInformation(int customerID);

        Task<CustomerReportDto> GetCustomerReportData(int customerID);
    }
}

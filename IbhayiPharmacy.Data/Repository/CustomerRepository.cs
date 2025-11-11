using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models.Customer;
using IbhayiPharmacy.Data.Models.Customer.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace IbhayiPharmacy.Data.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ISqlDataAccess _db;

        public CustomerRepository(ISqlDataAccess db)
        {
            _db = db;
        }

        public async Task<bool> AddCustomer(CustomerViewModel customer)
        {
            try
            {
                bool isAdded = false;
                var parameters = new
                {
                    FirstName = customer.FirstName,
                    LastName = customer.LastName,
                    IDNumber = customer.IDNumber,
                    Cellphone = customer.Cellphone,
                    Email = customer.Email,
                    Password = customer.Password
                };

                await _db.SaveData("Customer.sp_AddCustomer", parameters);
                isAdded = true;
                var customerID = await GetCustomerIdByEmail(customer.Email);

                foreach(var allergy in customer.SelectedIngredientIDs)
                {
                    await AddCustomerAllergy(customerID, allergy);
                }
                return isAdded;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<ActiveIngredient>> GetActiveIngredients()
        {
            try
            {
                var result = await _db.GetData<ActiveIngredient, dynamic>("Customer.sp_GetActiveIngredients", new { });
                return result.Any() ? result : Enumerable.Empty<ActiveIngredient>();
            }
            catch
            {
                return Enumerable.Empty<ActiveIngredient>();
            }
        }

        public async Task<IEnumerable<CustomerAllergyViewModel>> GetAllergyByCustomerId(int customerId)
        {
            try
            {
                var result = await _db.GetData<CustomerAllergyViewModel, dynamic>("Customer.sp_GetAllergyByCustomerId", new { CustomerID = customerId });
                return result.Any() ? result : Enumerable.Empty<CustomerAllergyViewModel>();
            }
            catch
            {
                return Enumerable.Empty<CustomerAllergyViewModel>();
            }
        }

        public async Task<bool> AddCustomerAllergy(int customerId, int ingredientId)
        {
            try
            {
                var parameters = new { CustomerID = customerId, IngredientID = ingredientId };
                await _db.SaveData("Customer.sp_AddCustomerAllergy", parameters);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> GetCustomerIdByEmail(string email)
        {
            try
            {
                var result = await _db.GetData<int, dynamic>("Customer.sp_GetCustomerIdByEmail", new { Email = email });
                return result.FirstOrDefault();
            }
            catch
            {
                return 0;
            }
        }

        public async Task<IEnumerable<DoctorViewModel>> GetDoctors()
        {
            try
            {
                var doctors = await _db.GetData<DoctorViewModel, dynamic>("Customer.sp_GetDoctors", new { });
                return doctors.Any() ? doctors : Enumerable.Empty<DoctorViewModel>();
            }
            catch
            {
                return Enumerable.Empty<DoctorViewModel>();
            }
        }

        public async Task<IEnumerable<PharmacistViewModel>> GetPharmacists()
        {
            try
            {
                var pharmacists = await _db.GetData<PharmacistViewModel, dynamic>("Customer.sp_GetPharmacists", new { });
                return pharmacists.Any() ? pharmacists : Enumerable.Empty<PharmacistViewModel>();
            }
            catch
            {
                return Enumerable.Empty<PharmacistViewModel>();
            }
        }

        public async Task<string> GetUserFullName(int id)
        {
            try
            {
                var user = await _db.GetData<string, dynamic>("Customer.sp_GetUserFullName", new { UserId = id });
                return user.Any() ? user.FirstOrDefault() : null!;
            }
            catch
            {
                return null!;
            }
        }

        public async Task<Customer> UpdateCustomer(Customer user)
        {
            try
            {
                var _customer = new CustomerViewModel();

                if (user.CustomerID > 0)
                    _customer = await GetCustomerByID(user.CustomerID);
                else
                    return null!;

                if (_customer == null) return null!;


                _customer.FirstName = user.FirstName;
                _customer.LastName = user.LastName;
                _customer.Cellphone = user.Cellphone;

                await _db.SaveData<dynamic>("Customer.sp_UpdateCustomer", new { _customer.UserID, _customer.FirstName, _customer.LastName, _customer.Cellphone });

                var _user = await _db.GetData<Customer, dynamic>("Customer.sp_GetCustomerById", new { user.CustomerID });
                return _user.Any() ? _user.FirstOrDefault() : null!;
            }
            catch
            {
                return null!;
            }
        }

        public async Task<bool> ChangePassword(int userId, string password)
        {
            try
            {
                await _db.SaveData<dynamic>("Customer.sp_ChangeCustomerPassword", new { userId, password });
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<CustomerViewModel> GetCustomerByID(int customerID)
        {
            try
            {
                var customer = await _db.GetData<CustomerViewModel, dynamic>("Customer.sp_GetCustomerByID", new { customerID});

                return customer.Any() ? customer.FirstOrDefault() : null!;
            }
            catch
            {
                return null!;
            }
        }

        public async Task<DashboardViewModel> GetDashboardInformation(int customerID)
        {
            try
            {
                var dashboard = await _db.GetData<DashboardViewModel, dynamic>("Customer.sp_GetDashboardInformation", new { customerID } );

                var data = dashboard.FirstOrDefault();

                if( data != null )
                {
                    data.OrderSummary = await _db.GetData<OrderStatusDto, dynamic>("Customer.sp_GetOrderStatusSummary", new { customerID });

                    data.PrescriptionTrends = await _db.GetData<PrescriptionTrendDto, dynamic>("Customer.sp_GetPrescriptionTrends", new { customerID });
                }
                else
                {
                    return null!;
                }

                return data;
            }
            catch
            {
                return null!;
            }
        }

        public async Task<CustomerReportDto> GetCustomerReportData(int customerID)
        {
            try
            {
                var result = await _db.GetData<CustomerReportDto, dynamic>("Customer.sp_GetCustomerReportData", new { customerID});

                var data = result.FirstOrDefault();

                data.OrderSummary = await _db.GetData<OrderStatusDto, dynamic>("Customer.sp_GetOrderStatusSummary", new {customerID});

                data.PrescriptionTrends = await _db.GetData<PrescriptionTrendDto, dynamic>("Customer.sp_GetPrescriptionTrends", new { customerID });

                data.Allergies = await _db.GetData<AllergySummaryDto, dynamic>("Customer.sp_GetAllergySummary", new {customerID});

                return data;
            }
            catch
            {
                return new CustomerReportDto();
            }
        }
    }
}

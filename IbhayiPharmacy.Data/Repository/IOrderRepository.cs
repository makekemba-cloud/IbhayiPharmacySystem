using IbhayiPharmacy.Data.Models.Customer;
using IbhayiPharmacy.Data.Models.Customer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
    public interface IOrderRepository
    {
        // Get orders By CustomerID
        Task<List<OrderViewModel>> GetOrdersByCustomerId(int customerId);

        // Get order By OrderID (includes order lines)
        Task<OrderViewModel?> GetOrderById(int orderId);

        // Add Order (accepts Order model). Returns newly created OrderID (or 0 on failure).
        Task<int> AddOrder(Order order);

        Task<bool> AddOrderLines(IEnumerable<OrderLine> orders);
        Task<IEnumerable<OrderLineViewModel>> GetOrderLineByOrderID(int orderID);
    }
}

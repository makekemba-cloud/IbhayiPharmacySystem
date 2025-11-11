using IbhayiPharmacy.Data.DataAccess;
using IbhayiPharmacy.Data.Models.Customer;
using IbhayiPharmacy.Data.Models.Customer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Repository
{
	public class OrderRepository : IOrderRepository
	{
		private readonly ISqlDataAccess _db;

		public OrderRepository(ISqlDataAccess db)
		{
			_db = db;
		}

		public async Task<int> AddOrder(Order order)
		{
			try
			{
				await _db.SaveData("Customer.sp_AddOrder", new
				{
					CustomerID = order.CustomerID,
					PharmacistID = order.PharmacistID,
					OrderDate = order.OrderDate
				});

				var orderID = await _db.GetData<int, dynamic>("Customer.sp_GetOrderID", new { order.CustomerID, order.PharmacistID, order.OrderDate });

				return orderID.FirstOrDefault();
			}
			catch
			{
				return 0;
			}
		}

		public async Task<OrderViewModel?> GetOrderById(int orderId)
		{
			try
			{
				var order = (await _db.GetData<OrderViewModel, dynamic>("Customer.sp_GetOrderById", new { orderId })).FirstOrDefault();

				if (order == null)
					return null;
				try
				{
					var lines = await _db.GetData<OrderLineViewModel, dynamic>("Customer.sp_GetOrderLinesByOrderId", new { orderId });
					order.OrderItems = lines.ToList();
				}
				catch
				{
					// ignore missing SP for now
					order.OrderItems = new List<OrderLineViewModel>();
				}

				return order;
			}
			catch
			{
				return null;
			}
		}

		public async Task<List<OrderViewModel>> GetOrdersByCustomerId(int customerId)
		{
			try
			{
				var orders = await _db.GetData<OrderViewModel, dynamic>("Customer.sp_GetOrdersByCustomerId", new { customerId });
				return orders.ToList();
			}
			catch
			{
				return new List<OrderViewModel>();
			}
		}

		public async Task<bool> AddOrderLines(IEnumerable<OrderLine> orders)
		{
			try
			{
				if(orders.Any())
				{
					foreach(var order in orders)
					{
						await _db.SaveData<dynamic>("Customer.sp_AddOrderLine", new
						{
							order.OrderID,
							order.MedicationID,
							order.PrescriptionLineID,
							order.Quantity,
							order.UnitPrice,
							order.TotalPrice
						});
					}
					return true;
				}
				else
				{
					return false;
				}
			}
			catch
			{
				return false;
			}
		}

		public async Task<IEnumerable<OrderLineViewModel>> GetOrderLineByOrderID(int orderID)
		{
			try
			{
				var orders = await _db.GetData<OrderLineViewModel, dynamic>("Customer.sp_GetOrderLineByOrderID", new {orderID});
				return orders.Any()? orders.ToList() : Enumerable.Empty<OrderLineViewModel>().ToList();
			}
			catch
			{
				return Enumerable.Empty<OrderLineViewModel>().ToList();
			}
		}

    }
}


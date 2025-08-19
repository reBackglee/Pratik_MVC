using Microsoft.AspNetCore.Mvc;

namespace Pratik_MVC.Controllers
{
    public class CustomerOrdersController : Controller
    {
        public IActionResult Index()
        {
            var customer = new Customer
            {
                Id = 102,
                FirstName = "Dua",
                LastName = "Lipa",
                Email = "dsdsf@mail.com"

            };

            var order1 = new Order
            {
                Id = 1,
                ProductName = "Ayran",
                Price = 35,
                Quantity = 1
            };

            var order2 = new Order
            {
                Id = 2,
                ProductName = "Soda",
                Price = 45,
                Quantity = 1
            };

            var customerOrderViewModel = new CustomerOrderViewModel
            {
                Customer = customer,
                Orders = new List<Order> { order1, order2 }
            };

            return View(customerOrderViewModel);
        }
    }
}

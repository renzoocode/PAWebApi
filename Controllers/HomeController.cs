// ============================================================
// FILE 3: Controllers/HomeController.cs
// ============================================================
using Microsoft.AspNetCore.Mvc;
using ProjectApplication.webapi.Filters;
using ProjectApplication.webapi.Services;

namespace ProjectApplication.webapi.Controllers
{
    [AuthorizeSession]
    public class HomeController : Controller
    {
        private readonly ISupplyItemService _supplyItemService;

        public HomeController(ISupplyItemService supplyItemService)
        {
            _supplyItemService = supplyItemService;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _supplyItemService.GetAllSupplyItemsAsync();

            ViewBag.TotalSupplies = items.Count;
            ViewBag.LowStock = items.Count(x => x.Quantity < x.ReorderLevel);
            ViewBag.ExpiringSoon = items.Count(x => x.ExpirationDate <= DateTime.Now.AddDays(30));
            ViewBag.UserEmail = HttpContext.Session.GetString("UserEmail");

            return View(items);
        }
    }
}

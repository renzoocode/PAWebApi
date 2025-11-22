// ============================================================
// FILE: Controllers/SupplyItemController.cs (UPDATED)
// ============================================================
using Microsoft.AspNetCore.Mvc;
using ProjectApplication.Integration.Entities;
using ProjectApplication.webapi.Filters;
using ProjectApplication.webapi.Services;

namespace ProjectApplication.webapi.Controllers
{
    [AuthorizeSession]
    public class SupplyItemController : Controller
    {
        private readonly ISupplyItemService _service;

        public SupplyItemController(ISupplyItemService service)
        {
            _service = service;
        }

        // GET: /SupplyItem
        public async Task<IActionResult> Index()
        {
            var items = await _service.GetAllSupplyItemsAsync();

            ViewBag.TotalSupplies = items.Count;
            ViewBag.LowStock = items.Count(x => x.Quantity < x.ReorderLevel);
            ViewBag.ExpiringSoon = items.Count(x => x.ExpirationDate <= DateTime.Now.AddDays(30));

            return View(items);
        }

        // GET: /SupplyItem/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /SupplyItem/Create
        [HttpPost]
        public async Task<IActionResult> Create(SupplyItem item)
        {
            if (!ModelState.IsValid)
                return View(item);

            var result = await _service.AddSupplyItemAsync(item);

            if (result != null)
            {
                TempData["Success"] = $"Supply item created successfully! ID: {result.Id}";
                TempData["ApiResponse"] = $"POST /api/unknown - {result.Message} | Created At: {result.CreatedAt}";
            }

            return RedirectToAction("Index");
        }

        // GET: /SupplyItem/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _service.GetSupplyItemByIdAsync(id);
            if (item == null)
                return NotFound();

            return View(item);
        }

        // POST: /SupplyItem/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(SupplyItem item)
        {
            if (!ModelState.IsValid)
                return View(item);

            var result = await _service.UpdateSupplyItemAsync(item);

            if (result != null)
            {
                TempData["Success"] = $"Supply item updated successfully!";
                TempData["ApiResponse"] = $"PUT /api/unknown/{item.Id} - {result.Message} | Updated At: {result.UpdatedAt}";
            }

            return RedirectToAction("Index");
        }

        // GET: /SupplyItem/Patch/5
        public async Task<IActionResult> Patch(int id)
        {
            var item = await _service.GetSupplyItemByIdAsync(id);
            if (item == null)
                return NotFound();

            return View(item);
        }

        // POST: /SupplyItem/Patch/5
        [HttpPost]
        public async Task<IActionResult> Patch(int id, int quantity)
        {
            var result = await _service.PatchSupplyItemAsync(id, quantity);

            if (result != null)
            {
                TempData["Success"] = $"Supply item quantity patched successfully!";
                TempData["ApiResponse"] = $"PATCH /api/unknown/{id} - {result.Message} | New Quantity: {result.Quantity}";
            }

            return RedirectToAction("Index");
        }

        // GET: /SupplyItem/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _service.GetSupplyItemByIdAsync(id);
            if (item == null)
                return NotFound();

            return View(item);
        }

        // POST: /SupplyItem/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _service.DeleteSupplyItemAsync(id);

            if (result)
            {
                TempData["Success"] = "Supply item deleted successfully!";
                TempData["ApiResponse"] = $"DELETE /api/unknown/{id} - Deleted via Reqres API (returned 204)";
            }

            return RedirectToAction("Index");
        }
    }
}
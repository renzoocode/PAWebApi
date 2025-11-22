// ============================================================
// FILE 6: Controllers/ResourceController.cs
// ============================================================
using Microsoft.AspNetCore.Mvc;
using ProjectApplication.webapi.Filters;
using ProjectApplication.webapi.Services;

namespace ProjectApplication.webapi.Controllers
{
    [AuthorizeSession]
    public class ResourceController : Controller
    {
        private readonly IResourceService _resourceService;

        public ResourceController(IResourceService resourceService)
        {
            _resourceService = resourceService;
        }

        // GET: /Resource
        public async Task<IActionResult> Index()
        {
            var resources = await _resourceService.GetAllResourcesAsync();
            return View(resources);
        }

        // GET: /Resource/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var resource = await _resourceService.GetResourceByIdAsync(id);
            if (resource == null)
                return NotFound();

            return View(resource);
        }
    }
}
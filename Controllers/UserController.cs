// ============================================================
// FILE 5: Controllers/UserController.cs
// ============================================================
using Microsoft.AspNetCore.Mvc;
using ProjectApplication.Integration.Entities;
using ProjectApplication.webapi.Filters;
using ProjectApplication.webapi.Services;

namespace ProjectApplication.webapi.Controllers
{
    [AuthorizeSession]
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: /User
        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllUsersAsync();
            return View(users);
        }

        // GET: /User/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        // GET: /User/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /User/Create
        [HttpPost]
        public async Task<IActionResult> Create(User user)
        {
            var result = await _userService.CreateUserAsync(user);
            if (result != null)
            {
                TempData["Success"] = $"User created! ID: {result.Id}, Created At: {result.CreatedAt}";
                TempData["ApiResponse"] = $"POST Response - ID: {result.Id}, Name: {result.Name}, Job: {result.Job}";
            }
            return RedirectToAction("Index");
        }

        // GET: /User/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        // POST: /User/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, User user)
        {
            var result = await _userService.UpdateUserAsync(id, user);
            if (result != null)
            {
                TempData["Success"] = $"User updated (PUT)! Updated At: {result.UpdatedAt}";
                TempData["ApiResponse"] = $"PUT Response - Name: {result.Name}, Job: {result.Job}";
            }
            return RedirectToAction("Index");
        }

        // GET: /User/Patch/5
        public async Task<IActionResult> Patch(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        // POST: /User/Patch/5
        [HttpPost]
        public async Task<IActionResult> Patch(int id, string job)
        {
            var result = await _userService.PatchUserJobAsync(id, job);
            if (result != null)
            {
                TempData["Success"] = $"User patched (PATCH)! Updated At: {result.UpdatedAt}";
                TempData["ApiResponse"] = $"PATCH Response - Job: {result.Job}";
            }
            return RedirectToAction("Index");
        }

        // POST: /User/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            if (result)
            {
                TempData["Success"] = "User deleted successfully! (DELETE returned 204)";
            }
            return RedirectToAction("Index");
        }
    }
}
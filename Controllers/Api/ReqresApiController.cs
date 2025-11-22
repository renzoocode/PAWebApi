// ============================================================
// FILE: Controllers/Api/ReqresApiController.cs (UPDATED)
// Replace Resource with Supply Items
// ============================================================
using Microsoft.AspNetCore.Mvc;
using ProjectApplication.Integration.Entities;
using ProjectApplication.webapi.Services;

namespace ProjectApplication.webapi.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReqresApiController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly ISupplyItemService _supplyItemService;

        public ReqresApiController(
            IAuthService authService,
            IUserService userService,
            ISupplyItemService supplyItemService)
        {
            _authService = authService;
            _userService = userService;
            _supplyItemService = supplyItemService;
        }

        #region AUTHENTICATION - POST

        /// <summary>
        /// Login using Reqres API (POST /api/login)
        /// Test with: eve.holt@reqres.in / cityslicka
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _authService.LoginAsync(request.Email, request.Password);

            if (result.Success)
                return Ok(new
                {
                    method = "POST",
                    endpoint = "/api/login",
                    token = result.Token,
                    message = "Login successful!"
                });

            return BadRequest(new { error = result.Error });
        }

        #endregion

        #region USERS - GET, POST, PUT, PATCH, DELETE

        /// <summary>
        /// Get all users (Reqres API + Locally Created)
        /// </summary>
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(new
            {
                method = "GET",
                endpoint = "/api/users",
                message = "Users from Reqres API (IDs 1-12) + Locally Created (IDs 100+)",
                count = users.Count,
                data = users
            });
        }

        /// <summary>
        /// Get single user by ID
        /// </summary>
        [HttpGet("users/{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);

            if (user == null)
                return NotFound(new { error = $"User with ID {id} not found" });

            return Ok(new
            {
                method = "GET",
                endpoint = $"/api/users/{id}",
                data = user
            });
        }

        /// <summary>
        /// Create user (POST to Reqres API + Store Locally)
        /// </summary>
        [HttpPost("users")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Job = request.Job
            };

            var result = await _userService.CreateUserAsync(user);

            if (result == null)
                return BadRequest(new { error = "Failed to create user" });

            return Created($"/api/users/{result.Id}", new
            {
                method = "POST",
                endpoint = "/api/users",
                message = "Created via Reqres API and stored locally",
                data = result
            });
        }

        /// <summary>
        /// Full update user (PUT to Reqres API)
        /// </summary>
        [HttpPut("users/{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] CreateUserRequest request)
        {
            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Job = request.Job
            };

            var result = await _userService.UpdateUserAsync(id, user);

            if (result == null)
                return BadRequest(new { error = "Failed to update user" });

            return Ok(new
            {
                method = "PUT",
                endpoint = $"/api/users/{id}",
                message = "Full update via Reqres API",
                data = result
            });
        }

        /// <summary>
        /// Partial update user - Job only (PATCH to Reqres API)
        /// </summary>
        [HttpPatch("users/{id}")]
        public async Task<IActionResult> PatchUser(int id, [FromBody] PatchUserRequest request)
        {
            var result = await _userService.PatchUserJobAsync(id, request.Job);

            if (result == null)
                return BadRequest(new { error = "Failed to patch user" });

            return Ok(new
            {
                method = "PATCH",
                endpoint = $"/api/users/{id}",
                message = "Partial update (job only) via Reqres API",
                data = result
            });
        }

        /// <summary>
        /// Delete user (DELETE to Reqres API)
        /// </summary>
        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteUserAsync(id);

            if (!result)
                return BadRequest(new { error = "Failed to delete user" });

            return Ok(new
            {
                method = "DELETE",
                endpoint = $"/api/users/{id}",
                message = "Deleted via Reqres API (returned 204 No Content)"
            });
        }

        #endregion

        #region SUPPLY ITEMS - GET, POST, PUT, PATCH, DELETE

        /// <summary>
        /// Get all supply items
        /// </summary>
        [HttpGet("supplyitems")]
        public async Task<IActionResult> GetAllSupplyItems()
        {
            var items = await _supplyItemService.GetAllSupplyItemsAsync();
            return Ok(new
            {
                method = "GET",
                endpoint = "/api/unknown",
                message = "All medical supply items",
                count = items.Count,
                data = items
            });
        }

        /// <summary>
        /// Get single supply item by ID
        /// </summary>
        [HttpGet("supplyitems/{id}")]
        public async Task<IActionResult> GetSupplyItemById(int id)
        {
            var item = await _supplyItemService.GetSupplyItemByIdAsync(id);

            if (item == null)
                return NotFound(new { error = $"Supply item with ID {id} not found" });

            return Ok(new
            {
                method = "GET",
                endpoint = $"/api/unknown/{id}",
                data = item
            });
        }

        /// <summary>
        /// Create supply item (POST to Reqres API + Store Locally)
        /// </summary>
        [HttpPost("supplyitems")]
        public async Task<IActionResult> CreateSupplyItem([FromBody] CreateSupplyItemRequest request)
        {
            var item = new SupplyItem
            {
                Name = request.Name,
                Category = request.Category,
                Quantity = request.Quantity,
                ReorderLevel = request.ReorderLevel,
                ExpirationDate = request.ExpirationDate,
                Supplier = request.Supplier
            };

            var result = await _supplyItemService.AddSupplyItemAsync(item);

            if (result == null)
                return BadRequest(new { error = "Failed to create supply item" });

            return Created($"/api/supplyitems/{result.Id}", new
            {
                method = "POST",
                endpoint = "/api/unknown",
                message = "Created via Reqres API and stored locally",
                data = result
            });
        }

        /// <summary>
        /// Full update supply item (PUT to Reqres API)
        /// </summary>
        [HttpPut("supplyitems/{id}")]
        public async Task<IActionResult> UpdateSupplyItem(int id, [FromBody] CreateSupplyItemRequest request)
        {
            var item = new SupplyItem
            {
                Id = id,
                Name = request.Name,
                Category = request.Category,
                Quantity = request.Quantity,
                ReorderLevel = request.ReorderLevel,
                ExpirationDate = request.ExpirationDate,
                Supplier = request.Supplier
            };

            var result = await _supplyItemService.UpdateSupplyItemAsync(item);

            if (result == null)
                return BadRequest(new { error = "Failed to update supply item" });

            return Ok(new
            {
                method = "PUT",
                endpoint = $"/api/unknown/{id}",
                message = "Full update via Reqres API",
                data = result
            });
        }

        /// <summary>
        /// Partial update supply item - Quantity only (PATCH to Reqres API)
        /// </summary>
        [HttpPatch("supplyitems/{id}")]
        public async Task<IActionResult> PatchSupplyItem(int id, [FromBody] PatchSupplyItemRequest request)
        {
            var result = await _supplyItemService.PatchSupplyItemAsync(id, request.Quantity);

            if (result == null)
                return BadRequest(new { error = "Failed to patch supply item" });

            return Ok(new
            {
                method = "PATCH",
                endpoint = $"/api/unknown/{id}",
                message = "Partial update (quantity only) via Reqres API",
                data = result
            });
        }

        /// <summary>
        /// Delete supply item (DELETE to Reqres API)
        /// </summary>
        [HttpDelete("supplyitems/{id}")]
        public async Task<IActionResult> DeleteSupplyItem(int id)
        {
            var result = await _supplyItemService.DeleteSupplyItemAsync(id);

            if (!result)
                return BadRequest(new { error = "Failed to delete supply item" });

            return Ok(new
            {
                method = "DELETE",
                endpoint = $"/api/unknown/{id}",
                message = "Deleted via Reqres API (returned 204 No Content)"
            });
        }

        #endregion
    }

    #region Request DTOs

    public class CreateUserRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Job { get; set; } = string.Empty;
    }

    public class PatchUserRequest
    {
        public string Job { get; set; } = string.Empty;
    }

    public class CreateSupplyItemRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int ReorderLevel { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Supplier { get; set; } = string.Empty;
    }

    public class PatchSupplyItemRequest
    {
        public int Quantity { get; set; }
    }

    #endregion
}
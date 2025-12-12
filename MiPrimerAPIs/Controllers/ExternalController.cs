using Microsoft.AspNetCore.Mvc;
using MiPrimerAPI.Services;

namespace MiPrimerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExternalController : ControllerBase
    {
        private readonly ExternalApiService _apiService;

        public ExternalController(ExternalApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var result = await _apiService.GetUsersAsync();
            return Ok(result);
        }

        [HttpGet("users-typed")]
        public async Task<IActionResult> GetUsersTyped()
        {
            var users = await _apiService.GetUsersDeserializedAsync();
            return Ok(users);
        }
    }
}



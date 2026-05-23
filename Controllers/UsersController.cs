using GuardianPet.DTOs.Request;
using GuardianPet.Services;
using Microsoft.AspNetCore.Mvc;

namespace GuardianPet.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserRequestDTO dto)
        {
            var user = await _userService.CreateAsync(dto);
            return CreatedAtAction(nameof(FindById), new { id = user.Id }, user);
        }

        [HttpGet]
        public async Task<IActionResult> FindAll()
        {
            var users = await _userService.FindAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> FindById(long id)
        {
            var user = await _userService.FindByIdAsync(id);
            return Ok(user);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchByName([FromQuery] string name)
        {
            var users = await _userService.SearchByNameAsync(name);
            return Ok(users);
        }

        [HttpGet("email")]
        public async Task<IActionResult> FindByEmail([FromQuery] string email)
        {
            var user = await _userService.FindByEmailAsync(email);
            return Ok(user);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] UserRequestDTO dto)
        {
            var user = await _userService.UpdateAsync(id, dto);
            return Ok(user);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            await _userService.DeleteAsync(id);
            return NoContent();
        }
    }
}

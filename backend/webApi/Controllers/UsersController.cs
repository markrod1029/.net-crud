using Microsoft.AspNetCore.Mvc;
using webApi.Models;
using webApi.Repositories;
using webApi.Models;
using webApi.Repositories;

namespace webApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IRepository<User> _userRepo;
        public UsersController(IRepository<User> userRepo) { _userRepo = userRepo; }

        [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _userRepo.GetAll());
        [HttpGet("{id}")] public async Task<IActionResult> Get(int id) => (await _userRepo.GetById(id)) is User user ? Ok(user) : NotFound();
        [HttpPost] public async Task<IActionResult> Create(User user) => Ok(await _userRepo.Add(user));
        [HttpPut("{id}")] public async Task<IActionResult> Update(int id, User user) => id != user.Id ? BadRequest() : Ok(await _userRepo.Update(user));
        [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) => Ok(await _userRepo.Delete(id));
    }
}

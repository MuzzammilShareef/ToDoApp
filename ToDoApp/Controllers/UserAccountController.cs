using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using ToDoApp.Interface;
using ToDoApp.Models.Entities;

namespace ToDoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserAccountController : ControllerBase
    {
        private readonly IUserAccountService _userAccountService;

        public UserAccountController(IUserAccountService userAccountService)
        {
            _userAccountService = userAccountService;
        }

        [HttpGet]
        public async Task<List<UserAccount>> Get()
        {
            return await _userAccountService.GetAllAsync();
        }

        [HttpGet("{id}")]
        public async Task<UserAccount?> GetById(int id)
        {
            return await _userAccountService.GetByIdAsync(id);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] UserAccount userAccount)
        {
            if (string.IsNullOrWhiteSpace(userAccount.FullName) ||
                string.IsNullOrWhiteSpace(userAccount.UserName) ||
                string.IsNullOrWhiteSpace(userAccount.Password))
            {
                return BadRequest("Invalid Request");
            }

            var createdUser = await _userAccountService.CreateAsync(userAccount);

            return CreatedAtAction(nameof(GetById), new { id = createdUser.Id }, createdUser);
        }
    }
}

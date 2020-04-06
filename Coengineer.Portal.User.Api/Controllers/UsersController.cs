using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.User.Service;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.User.Api.Controllers
{
    [ApiController]
    [Route("users")]
    public class UsersController : ControllerBase
    { 
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get(Guid userId)
        {
            var user = await _userService.GetUser(userId);
            return Ok(user);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromBody] DbRequest request)
        {
            var users = await _userService.GetUsers(request);
            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserCreateDto createEntity)
        {
            var createdEntity = await _userService.CreateUser(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UserUpdateDto updateEntity)
        {
            var updatedEntity = await _userService.UpdateUser(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deletedEntity = await _userService.DeleteUser(id);
            return Ok(deletedEntity);
        }
    }
}

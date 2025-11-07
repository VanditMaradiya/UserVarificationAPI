using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using UserVarificationAPI.Model;
using UserVarificationAPI.Repository;
using UserVarificationAPI.Services;

namespace UserVarificationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IRepository _repository;
        private readonly Service _service;
        public UsersController(IRepository repository, Service service)
        {
            _repository = repository;
            _service = service;
        }

        [HttpPost("Login")]
        public ActionResult Index([FromBody] User? user)
        {

            var Login = _repository.GetUser(user.UserName, user.Password);
            if (Login != null)
            {
                var token = _service.GenrateToken(user);

                return Ok(new { token });
            }
            else
            {
                return BadRequest(new { msg = "Invalid User and Password" });
            }
        }

        [Authorize(Roles = "admin")]
        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var users = _repository.GetAllUser();
            return Ok(users);
        }
    }
}

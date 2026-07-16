using Microsoft.AspNetCore.Mvc;
using Stage_2_Lesson_03_Homeworks.Models;
using Stage_2_Lesson_03_Homeworks.Services;

namespace Stage_2_Lesson_03_Homeworks.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly RespondentService _service;

        public UserController()
        {
            _service = new RespondentService();
        }


        [HttpPost]
        public IActionResult Create([FromBody] Person people)
        {
            var validator = new PersonValidator();
            var results = validator.Validate(people);

            if(!results.IsValid)
            {
                return BadRequest(results.Errors.Select(e => e.ErrorMessage));
            }

            var listFromService = _service.GetAll();

            var nextId = listFromService.Any() ? listFromService.Max(p => p.Id) + 1 : 1;

            people.Id = nextId;

            listFromService.Add(people);

            var updatedList = _service.SaveAll(listFromService);

            return Ok(updatedList);
        }


        [HttpGet]
        public IActionResult GetUser()
        {
            var users = _service.GetAll();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            var user = _service.GetAll().FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            return Ok(user);
        }

        [HttpGet("filter")]
        public IActionResult GetQuery([FromQuery] double? salary, [FromQuery] string? city)
        {
            var users = _service.GetAll();

            var filtered = users.Where(u =>
                  (salary == null || u.Salary == salary) &&
                  (city == null || u.PersonAddress?.City == city)
            );

            return Ok(filtered);
        }

        [HttpPut("update/{id}")]
        public IActionResult Update(int id, [FromBody] Person updatedUser)
        {
            var users = _service.GetAll();
            var user = users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

       
            user.FirstName = updatedUser.FirstName;
            user.LastName = updatedUser.LastName;
            user.JobPosition = updatedUser.JobPosition;
            user.Salary = updatedUser.Salary;
            user.WorkExperience = updatedUser.WorkExperience;
            user.PersonAddress = updatedUser.PersonAddress;

            _service.SaveAll(users);

            return Ok(user);
        }

        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var users = _service.GetAll();
            var user = users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            users.Remove(user);
            _service.SaveAll(users);

            return Ok(users);
        }

    }
}

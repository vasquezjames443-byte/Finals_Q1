using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        public static List<Todo> _todos = [];

        [HttpGet] public IActionResult Get() => Ok(_todos);

        [HttpPost]
        public IActionResult Post([FromBody] Todo newTodo)
        {
            if (string.IsNullOrWhiteSpace(newTodo.Title))
            {
                return BadRequest("Title cannot be empty.");
            }

            newTodo.Id = Guid.NewGuid();
            _todos.Add(newTodo);

            return Created($"/api/todos/{newTodo.Id}", newTodo);
        }

        [HttpPut("{id}")]
        public IActionResult Put(Guid id, [FromBody] Todo updatedTodo)
        {
            if (string.IsNullOrWhiteSpace(updatedTodo.Title))
            {
                return BadRequest("Title cannot be empty.");
            }

            var existingTodo = _todos.FirstOrDefault(t => t.Id == id);

            if (existingTodo == null)
            {
                return BadRequest("Todo not found.");
            }

            existingTodo.Title = updatedTodo.Title;
            existingTodo.Completed = updatedTodo.Completed;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                return BadRequest("Todo not found.");
            }

            _todos.Remove(todo);

            return NoContent();
        }
    }
}

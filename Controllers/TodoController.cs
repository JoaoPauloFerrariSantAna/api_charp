using API1.Data;
using API1.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly DataContext _context;

        public TodoController(DataContext context)
        {
            _context = context;
        }

        private bool DoesNotExists(Todo? todo)
        {
            return (todo == null);
        }


        // GET: api/<ValuesController>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.Todos.ToList<Todo>());
        }

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            Todo todo = _context.Todos.FirstOrDefault(todo => todo.Id == id);

            if (DoesNotExists(todo)) return NotFound(new { msg = "TODO not found" });

            return Ok(todo);
        }

        [HttpPost("{id}")]

        // POST api/<ValuesController>
        [HttpPost]
        public IActionResult Post([FromBody] Todo postedTodo)
        {
            if (postedTodo == null) return BadRequest(new { msg = "Failure to create a todo!" });

            if (_context.Todos.Any<Todo>(todos => todos.Id == postedTodo.Id)) return Conflict(new { msg = "Todo already exists" });

            _context.Todos.Add(postedTodo);
            _context.SaveChanges();

            return CreatedAtAction(nameof(Get), new { id = postedTodo.Id, name = postedTodo.Name });
        }

        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Todo updatedTodo)
        {
            if (updatedTodo == null) return BadRequest(new { msg = "Failure to create a todo!" });

            Todo actualTodo = _context.Todos.FirstOrDefault<Todo>(x => x.Id == updatedTodo.Id);

            if (DoesNotExists(actualTodo)) return NotFound(new { msg = "Todo Not found" });

            _context.Entry(actualTodo).CurrentValues.SetValues(updatedTodo);

            return Accepted(actualTodo);
        }

        [HttpPatch("{id}")]
        public IActionResult Patch(int id, [FromBody] Todo patchedTodo)
        {
            if (patchedTodo == null) return BadRequest(new { msg = "Failure to patch todo!" });

            Todo actualTodo = NewMethod(id);

            if (DoesNotExists(actualTodo)) return BadRequest(new { msg = "Unknown item in list" });

            return Ok(patchedTodo);
        }

        private Todo NewMethod(int id)
        {
            return _context.Todos.FirstOrDefault<Todo>(x => x.Id == id);
        }

        // DELETE api/<ValuesController>/5
        /*[HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            Todo todo = todoList.Find(x => x.Id == id);

            if (todo == null) return BadRequest(new { msg = "Unknown item to delete" });

            todoList.Remove(todo);

            return Ok(todo);
        }
        */
    }
}
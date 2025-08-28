using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using todolist.DTOs;
using ToDoList.Models;

namespace ToDoList.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TodoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/todo
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<Todo>>>> GetTodos()
        {
            try
            {
                var todos = await _context.ToDos.ToListAsync();
                return Ok(new ApiResponse<IEnumerable<Todo>>(true, todos, "Lấy danh sách thành công"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<IEnumerable<Todo>>(false, null, "Lỗi server", ex.Message));
            }
        }

        // GET: api/todo/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Todo>> GetTodo(int id)
        {
            try
            {
                var todo = await _context.ToDos.FindAsync(id);

                if (todo == null)
                {
                    return NotFound($"Không tìm thấy Todo với Id: {id}");
                }

                return Ok(todo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {ex.Message}");
            }
        }

        // POST: api/todo
        [HttpPost]
        public async Task<ActionResult<ApiResponse<Todo>>> PostTodo([FromBody] Todo todo)
        {
            try
            {
                _context.ToDos.Add(todo);
                await _context.SaveChangesAsync();
                return Ok(new ApiResponse<Todo>(true, todo, "Tạo Todo thành công"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<Todo>(false, null, "Lỗi server", ex.Message));
            }
        }


        // PUT: api/todo/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<Todo>>> PutTodo(int id, [FromBody] Todo todo)
        {
            try
            {
                if (id != todo.Id)
                    return BadRequest(new ApiResponse<Todo>(false, null, "Id không khớp"));

                var existingTodo = await _context.ToDos.FindAsync(id);
                if (existingTodo == null)
                    return NotFound(new ApiResponse<Todo>(false, null, $"Không tìm thấy Todo với Id: {id}"));

                existingTodo.Title = todo.Title;
                existingTodo.IsDone = todo.IsDone;
                await _context.SaveChangesAsync();

                return Ok(new ApiResponse<Todo>(true, existingTodo, "Cập nhật thành công"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<Todo>(false, null, "Lỗi server", ex.Message));
            }
        }

        // DELETE: api/todo/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<int>>> DeleteTodo(int id)
        {
            try
            {
                var todo = await _context.ToDos.FindAsync(id);
                if (todo == null)
                    return NotFound(new ApiResponse<int>(false, 0, $"Không tìm thấy Todo với Id: {id}"));

                _context.ToDos.Remove(todo);
                await _context.SaveChangesAsync();

                return Ok(new ApiResponse<int>(true, id, "Xóa thành công"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<int>(false, 0, "Lỗi server", ex.Message));
            }
        }

        // BONUS: Đánh dấu hoàn thành/chưa hoàn thành
        [HttpPatch("{id}/toggle")]
        public async Task<IActionResult> ToggleTodo(int id)
        {
            try
            {
                var todo = await _context.ToDos.FindAsync(id);
                if (todo == null)
                {
                    return NotFound($"Không tìm thấy Todo với Id: {id}");
                }

                todo.IsDone = !todo.IsDone;
                await _context.SaveChangesAsync();

                return Ok(todo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {ex.Message}");
            }
        }

        // BONUS: Lấy thống kê
        [HttpGet("stats")]
        public async Task<ActionResult> GetStats()
        {
            try
            {
                var total = await _context.ToDos.CountAsync();
                var completed = await _context.ToDos.CountAsync(t => t.IsDone);
                var pending = total - completed;

                return Ok(new
                {
                    Total = total,
                    Completed = completed,
                    Pending = pending,
                    CompletionRate = total > 0 ? (double)completed / total * 100 : 0
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {ex.Message}");
            }
        }
    }
}
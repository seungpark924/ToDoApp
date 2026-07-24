using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/todos")]
public class TodoController : ControllerBase
{
    private readonly TodoRepository _repo;

    public TodoController(TodoRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public ActionResult<IEnumerable<TodoItem>> GetAll()
    {
        return Ok(_repo.GetAll());
    }

   
    [HttpPost]
    public ActionResult<TodoItem> Create([FromBody] CreateTodoDto dto)
    {
        var item = _repo.Add(dto.Title);
        return Ok(item);
    }


    [HttpPut("{id}")]
    public ActionResult<TodoItem> Update(int id, [FromBody] UpdateTodoDto dto)
    {
        var item = _repo.Update(id, dto.IsComplete);
        return item == null ? NotFound() : Ok(item);
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        return _repo.Delete(id) ? NoContent() : NotFound();
    }
}
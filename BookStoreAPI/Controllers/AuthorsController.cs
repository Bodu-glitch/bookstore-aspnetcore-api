using BookStoreAPI.DTOs.Author;
using BookStoreAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorService _authorService;

    public AuthorsController(IAuthorService authorService) => _authorService = authorService;

    /// <summary>Lấy danh sách tất cả tác giả</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _authorService.GetAllAsync());

    /// <summary>Lấy thông tin tác giả theo ID</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var author = await _authorService.GetByIdAsync(id);
        if (author is null)
            return NotFound(new { message = $"Không tìm thấy tác giả có ID = {id}" });
        return Ok(author);
    }

    /// <summary>Thêm tác giả mới — yêu cầu quyền Admin</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateAuthorDto dto)
    {
        var created = await _authorService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Cập nhật tác giả — yêu cầu quyền Admin</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateAuthorDto dto)
    {
        var updated = await _authorService.UpdateAsync(id, dto);
        if (updated is null)
            return NotFound(new { message = $"Không tìm thấy tác giả có ID = {id}" });
        return Ok(updated);
    }

    /// <summary>Xóa tác giả — yêu cầu quyền Admin</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _authorService.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = $"Không tìm thấy tác giả có ID = {id}" });
        return NoContent();
    }
}

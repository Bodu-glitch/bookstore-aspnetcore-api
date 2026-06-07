using BookStoreAPI.DTOs.Book;
using BookStoreAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;
    private readonly ILogger<BooksController> _logger;

    public BooksController(IBookService bookService, ILogger<BooksController> logger)
    {
        _bookService = bookService;
        _logger = logger;
    }

    /// <summary>Lấy danh sách tất cả sách</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var books = await _bookService.GetAllAsync();
        return Ok(books);
    }

    /// <summary>Lấy danh sách sách có phân trang</summary>
    [HttpGet("paged")]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 50) pageSize = 10;
        var result = await _bookService.GetPagedAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>Lấy thông tin một cuốn sách theo ID</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _bookService.GetByIdAsync(id);
        if (book is null)
        {
            _logger.LogWarning("Book ID {Id} not found", id);
            return NotFound(new { message = $"Không tìm thấy sách có ID = {id}" });
        }
        return Ok(book);
    }

    /// <summary>Tìm kiếm sách theo từ khóa, danh mục và khoảng giá</summary>
    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string? keyword,
        [FromQuery] int? categoryId,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice)
    {
        var books = await _bookService.SearchAsync(keyword ?? string.Empty, categoryId, minPrice, maxPrice);
        return Ok(books);
    }

    /// <summary>Tạo mới một cuốn sách — yêu cầu quyền Admin</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateBookDto dto)
    {
        var created = await _bookService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Cập nhật thông tin sách — yêu cầu quyền Admin</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBookDto dto)
    {
        var updated = await _bookService.UpdateAsync(id, dto);
        if (updated is null)
            return NotFound(new { message = $"Không tìm thấy sách có ID = {id}" });
        return Ok(updated);
    }

    /// <summary>Xóa một cuốn sách — yêu cầu quyền Admin</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _bookService.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = $"Không tìm thấy sách có ID = {id}" });
        return NoContent();
    }
}

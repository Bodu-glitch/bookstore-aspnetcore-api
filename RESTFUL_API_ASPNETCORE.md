# Đồ Án: RESTful API Development with ASP.NET Core Web API

> **Sinh viên thực hiện:** Nguyễn Đặng Gia Tường  
> **Môn học:** Phát triển ứng dụng Web  
> **Công nghệ:** ASP.NET Core Web API, Entity Framework Core, JWT Authentication, Swagger  
> **Demo project:** Book Store Management API

---

## Mục lục

1. [Tổng quan công nghệ](#1-tổng-quan-công-nghệ)
2. [Nguyên lý hoạt động của REST](#2-nguyên-lý-hoạt-động-của-rest)
3. [ASP.NET Core Web API — Kiến trúc & Pipeline](#3-aspnet-core-web-api--kiến-trúc--pipeline)
4. [Thiết kế dự án Demo](#4-thiết-kế-dự-án-demo)
5. [Thực hiện từng bước (Step-by-step)](#5-thực-hiện-từng-bước-step-by-step)
6. [Demo: Book Store Management API](#6-demo-book-store-management-api)
7. [Bảo mật với JWT Authentication](#7-bảo-mật-với-jwt-authentication)
8. [Tài liệu hóa API với Swagger](#8-tài-liệu-hóa-api-với-swagger)
9. [Kiểm thử API](#9-kiểm-thử-api)
10. [Khả năng ứng dụng thực tế](#10-khả-năng-ứng-dụng-thực-tế)
11. [Kết luận](#11-kết-luận)

---

## 1. Tổng quan công nghệ

### 1.1 REST là gì?

**REST** (Representational State Transfer) là một kiểu kiến trúc phần mềm được Roy Fielding định nghĩa năm 2000 trong luận văn tiến sĩ của ông. REST không phải là giao thức hay chuẩn, mà là một tập hợp các **ràng buộc kiến trúc** (architectural constraints) dành cho hệ thống phân tán.

Một API được gọi là **RESTful** khi nó tuân thủ 6 nguyên tắc sau:

| # | Nguyên tắc | Giải thích |
|---|---|---|
| 1 | **Client–Server** | Client và Server tách biệt, giao tiếp qua interface thống nhất |
| 2 | **Stateless** | Mỗi request chứa đủ thông tin để Server xử lý, Server không lưu session |
| 3 | **Cacheable** | Response phải khai báo có thể cache hay không để tối ưu hiệu năng |
| 4 | **Uniform Interface** | Giao diện thống nhất: URI xác định resource, thao tác qua HTTP methods |
| 5 | **Layered System** | Client không biết đang giao tiếp trực tiếp với Server hay qua proxy |
| 6 | **Code on Demand** (tùy chọn) | Server có thể gửi code thực thi về Client (JavaScript) |

### 1.2 HTTP Methods trong REST

```
GET     /api/books          → Lấy danh sách sách
GET     /api/books/{id}     → Lấy thông tin 1 cuốn sách
POST    /api/books          → Tạo mới một cuốn sách
PUT     /api/books/{id}     → Cập nhật toàn bộ thông tin sách
PATCH   /api/books/{id}     → Cập nhật một phần thông tin sách
DELETE  /api/books/{id}     → Xóa một cuốn sách
```

### 1.3 HTTP Status Codes quan trọng

```
200 OK              → Request thành công, trả về data
201 Created         → Tạo mới resource thành công
204 No Content      → Thành công nhưng không có data trả về (thường dùng cho DELETE)
400 Bad Request     → Request sai cú pháp hoặc thiếu dữ liệu
401 Unauthorized    → Chưa xác thực (chưa đăng nhập)
403 Forbidden       → Đã xác thực nhưng không có quyền
404 Not Found       → Resource không tồn tại
409 Conflict        → Xung đột dữ liệu (ví dụ: email đã tồn tại)
422 Unprocessable   → Dữ liệu không hợp lệ về mặt logic
500 Internal Error  → Lỗi phía Server
```

### 1.4 ASP.NET Core Web API là gì?

**ASP.NET Core Web API** là framework của Microsoft dùng để xây dựng HTTP API. Nó là một phần của ASP.NET Core — nền tảng web cross-platform, open-source, hiệu năng cao chạy trên .NET.

**Tại sao chọn ASP.NET Core Web API?**

- **Hiệu năng cao:** Thường xuyên đứng top trong benchmark TechEmpower
- **Cross-platform:** Chạy trên Windows, Linux, macOS
- **Dependency Injection tích hợp sẵn:** Không cần thư viện ngoài
- **Entity Framework Core:** ORM mạnh mẽ, hỗ trợ nhiều database
- **Swagger/OpenAPI tích hợp:** Tự động sinh tài liệu API
- **Hỗ trợ JWT, OAuth2** ngay trong framework

---

## 2. Nguyên lý hoạt động của REST

### 2.1 Vòng đời của một Request

```
Client                                          Server
  │                                               │
  │  HTTP Request (GET /api/books/1)              │
  │──────────────────────────────────────────────►│
  │                                               │
  │                                     [Middleware Pipeline]
  │                                     1. HTTPS Redirection
  │                                     2. Authentication
  │                                     3. Authorization
  │                                     4. Routing
  │                                     5. Controller Action
  │                                     6. Business Logic
  │                                     7. Database Query
  │                                               │
  │  HTTP Response (200 OK + JSON body)           │
  │◄──────────────────────────────────────────────│
  │                                               │
```

### 2.2 Resource vs Representation

Trong REST, **Resource** là khái niệm trừu tượng (một cuốn sách, một người dùng). **Representation** là cách biểu diễn resource đó trong một thời điểm cụ thể.

```
Resource:       "Cuốn sách có ID = 1"
URI:            /api/books/1
Representation: { "id": 1, "title": "Clean Code", "author": "Robert Martin" }
```

Client không thao tác trực tiếp với resource — Client gửi **representation** lên Server, và Server cập nhật trạng thái resource.

### 2.3 Stateless — Tại sao quan trọng?

Mỗi request phải tự chứa đủ thông tin xử lý. Server không lưu trạng thái của phiên làm việc.

```
✅ ĐÚNG (Stateless):
Request: GET /api/orders
Headers: Authorization: Bearer eyJhbGci...  ← token trong mỗi request

❌ SAI (Stateful):
// Server lưu: "User 5 đang ở màn hình orders"
Request: GET /api/current-page  ← dựa vào session phía server
```

**Lợi ích:** Dễ scale horizontal (thêm server), không cần sticky session.

---

## 3. ASP.NET Core Web API — Kiến trúc & Pipeline

### 3.1 Middleware Pipeline

ASP.NET Core xử lý request qua một **pipeline** gồm nhiều middleware. Mỗi middleware có thể xử lý request và/hoặc chuyển tiếp cho middleware tiếp theo.

```csharp
// Program.cs — Cấu hình pipeline
var app = builder.Build();

app.UseHttpsRedirection();   // Redirect HTTP → HTTPS
app.UseAuthentication();     // Xác thực (ai đang gọi?)
app.UseAuthorization();      // Phân quyền (có được làm không?)
app.MapControllers();        // Định tuyến đến Controller
```

Middleware hoạt động theo mô hình **"Russian Doll"** (búp bê Matryoshka):

```
Request ──► Middleware A ──► Middleware B ──► Middleware C ──► Endpoint
Response ◄── Middleware A ◄── Middleware B ◄── Middleware C ◄── Endpoint
```

### 3.2 Dependency Injection (DI)

ASP.NET Core có DI container tích hợp sẵn. Có 3 vòng đời service:

```csharp
// Transient: tạo mới mỗi lần inject
builder.Services.AddTransient<IEmailService, EmailService>();

// Scoped: tạo mới mỗi HTTP request (phổ biến nhất cho repository/service)
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IBookService, BookService>();

// Singleton: tạo một lần, dùng xuyên suốt app
builder.Services.AddSingleton<ICacheService, MemoryCacheService>();
```

### 3.3 Routing

ASP.NET Core dùng **Attribute Routing** cho Web API:

```csharp
[ApiController]
[Route("api/[controller]")]  // → /api/books
public class BooksController : ControllerBase
{
    [HttpGet]                       // GET /api/books
    [HttpGet("{id}")]               // GET /api/books/5
    [HttpPost]                      // POST /api/books
    [HttpPut("{id}")]               // PUT /api/books/5
    [HttpDelete("{id}")]            // DELETE /api/books/5
}
```

### 3.4 Model Binding & Validation

ASP.NET Core tự động bind dữ liệu từ request vào parameter của action:

```csharp
// Từ route: GET /api/books/5
public IActionResult Get([FromRoute] int id) { }

// Từ query string: GET /api/books?page=1&size=10
public IActionResult Get([FromQuery] int page, [FromQuery] int size) { }

// Từ request body (JSON): POST /api/books
public IActionResult Create([FromBody] CreateBookDto dto) { }

// Từ header: Authorization: Bearer token
public IActionResult Get([FromHeader] string authorization) { }
```

Validation dùng Data Annotations:

```csharp
public class CreateBookDto
{
    [Required(ErrorMessage = "Tên sách không được để trống")]
    [MaxLength(200)]
    public string Title { get; set; }

    [Required]
    [Range(0, 999999, ErrorMessage = "Giá phải từ 0 đến 999,999")]
    public decimal Price { get; set; }
}
```

Khi `[ApiController]` attribute được đặt trên controller, validation tự động trả về `400 Bad Request` nếu model không hợp lệ.

---

## 4. Thiết kế dự án Demo

### 4.1 Giới thiệu hệ thống

**Book Store Management API** — API quản lý nhà sách với các chức năng:

- Quản lý **sách** (CRUD)
- Quản lý **tác giả** (CRUD)
- Quản lý **danh mục** (CRUD)
- **Đăng ký / Đăng nhập** người dùng (JWT)
- **Tìm kiếm & lọc** sách theo nhiều tiêu chí
- **Phân trang** kết quả

### 4.2 Kiến trúc Layered (N-Tier)

```
📁 BookStoreAPI/
│
├── 📁 Controllers/          ← Tầng trình bày (Presentation Layer)
│   ├── BooksController.cs
│   ├── AuthorsController.cs
│   ├── CategoriesController.cs
│   └── AuthController.cs
│
├── 📁 Services/             ← Tầng nghiệp vụ (Business Logic Layer)
│   ├── Interfaces/
│   │   ├── IBookService.cs
│   │   └── IAuthService.cs
│   ├── BookService.cs
│   └── AuthService.cs
│
├── 📁 Repositories/         ← Tầng truy cập dữ liệu (Data Access Layer)
│   ├── Interfaces/
│   │   └── IBookRepository.cs
│   ├── BookRepository.cs
│   └── GenericRepository.cs
│
├── 📁 Models/               ← Entity / Domain Models
│   ├── Book.cs
│   ├── Author.cs
│   ├── Category.cs
│   └── User.cs
│
├── 📁 DTOs/                 ← Data Transfer Objects
│   ├── Book/
│   │   ├── CreateBookDto.cs
│   │   ├── UpdateBookDto.cs
│   │   └── BookResponseDto.cs
│   └── Auth/
│       ├── LoginDto.cs
│       └── RegisterDto.cs
│
├── 📁 Data/
│   └── AppDbContext.cs      ← Entity Framework Core DbContext
│
├── 📁 Middleware/
│   └── ExceptionMiddleware.cs
│
├── 📁 Helpers/
│   └── PaginationHelper.cs
│
└── Program.cs               ← Entry point & DI configuration
```

### 4.3 Database Schema

```
┌─────────────┐       ┌──────────────┐       ┌────────────────┐
│  categories │       │    books     │       │    authors     │
├─────────────┤       ├──────────────┤       ├────────────────┤
│ id (PK)     │◄──────│ category_id  │       │ id (PK)        │
│ name        │       │ id (PK)      │──────►│ name           │
│ description │       │ title        │       │ bio            │
└─────────────┘       │ author_id    │       │ date_of_birth  │
                      │ price        │       └────────────────┘
                      │ description  │
                      │ published_at │
                      │ stock        │
                      └──────────────┘
                             │
                    ┌────────────────┐
                    │     users      │
                    ├────────────────┤
                    │ id (PK)        │
                    │ username       │
                    │ email          │
                    │ password_hash  │
                    │ role           │
                    └────────────────┘
```

---

## 5. Thực hiện từng bước (Step-by-step)

### Bước 1: Khởi tạo dự án

```bash
# Tạo project mới
dotnet new webapi -n BookStoreAPI --framework net8.0
cd BookStoreAPI

# Cài đặt các packages cần thiết
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection
dotnet add package BCrypt.Net-Next
dotnet add package Swashbuckle.AspNetCore
```

### Bước 2: Cấu hình `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BookStoreDB;Trusted_Connection=True;"
  },
  "JwtSettings": {
    "SecretKey": "super-secret-key-must-be-at-least-32-chars",
    "Issuer": "BookStoreAPI",
    "Audience": "BookStoreClient",
    "ExpiresInMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Bước 3: Định nghĩa Models

```csharp
// Models/Category.cs
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ICollection<Book> Books { get; set; } = new List<Book>();
}

// Models/Author.cs
public class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public ICollection<Book> Books { get; set; } = new List<Book>();
}

// Models/Book.cs
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime PublishedAt { get; set; }
    public string? CoverImageUrl { get; set; }

    // Foreign keys
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }

    // Navigation properties
    public Author Author { get; set; } = null!;
    public Category Category { get; set; } = null!;
}

// Models/User.cs
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User";  // "User" hoặc "Admin"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

### Bước 4: Cấu hình DbContext (Entity Framework Core)

```csharp
// Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Cấu hình Book
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
            entity.Property(b => b.Price).HasColumnType("decimal(18,2)");

            // Relationship: Book → Author (nhiều sách, một tác giả)
            entity.HasOne(b => b.Author)
                  .WithMany(a => a.Books)
                  .HasForeignKey(b => b.AuthorId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Relationship: Book → Category
            entity.HasOne(b => b.Category)
                  .WithMany(c => c.Books)
                  .HasForeignKey(b => b.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed data mẫu
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Lập trình", Description = "Sách về công nghệ phần mềm" },
            new Category { Id = 2, Name = "Kinh tế", Description = "Sách kinh doanh và tài chính" }
        );

        modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, Name = "Robert C. Martin", Bio = "Uncle Bob, tác giả Clean Code" },
            new Author { Id = 2, Name = "Martin Fowler", Bio = "Chuyên gia về kiến trúc phần mềm" }
        );
    }
}
```

### Bước 5: Tạo DTOs

DTO (Data Transfer Object) là lớp trung gian giữa Client và Model nội bộ. Dùng DTO để:
- Kiểm soát dữ liệu trả về (không lộ password hash, v.v.)
- Validate input từ client
- Tránh over-posting attack

```csharp
// DTOs/Book/CreateBookDto.cs
public class CreateBookDto
{
    [Required(ErrorMessage = "Tên sách không được để trống")]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    [Range(0, 999999, ErrorMessage = "Giá phải từ 0 đến 999,999")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    [Required]
    public DateTime PublishedAt { get; set; }

    [Required]
    public int AuthorId { get; set; }

    [Required]
    public int CategoryId { get; set; }
}

// DTOs/Book/BookResponseDto.cs
public class BookResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime PublishedAt { get; set; }
    public string? CoverImageUrl { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
}

// DTOs/Auth/RegisterDto.cs
public class RegisterDto
{
    [Required]
    [MinLength(3)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
    public string Password { get; set; } = string.Empty;
}

// DTOs/Auth/LoginDto.cs
public class LoginDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
```

### Bước 6: Repository Pattern

Repository Pattern tách biệt logic truy cập dữ liệu khỏi business logic, giúp dễ test và thay đổi database.

```csharp
// Repositories/Interfaces/IGenericRepository.cs
public interface IGenericRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<T> CreateAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}

// Repositories/GenericRepository.cs
public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync()
        => await _dbSet.AsNoTracking().ToListAsync();

    public async Task<T?> GetByIdAsync(int id)
        => await _dbSet.FindAsync(id);

    public async Task<T> CreateAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }
}

// Repositories/Interfaces/IBookRepository.cs
public interface IBookRepository : IGenericRepository<Book>
{
    Task<IEnumerable<Book>> GetBooksWithDetailsAsync();
    Task<Book?> GetBookWithDetailsAsync(int id);
    Task<IEnumerable<Book>> SearchBooksAsync(string keyword, int? categoryId, decimal? minPrice, decimal? maxPrice);
    Task<(IEnumerable<Book> Books, int TotalCount)> GetPagedAsync(int page, int pageSize);
}

// Repositories/BookRepository.cs
public class BookRepository : GenericRepository<Book>, IBookRepository
{
    public BookRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Book>> GetBooksWithDetailsAsync()
        => await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .AsNoTracking()
            .ToListAsync();

    public async Task<Book?> GetBookWithDetailsAsync(int id)
        => await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task<IEnumerable<Book>> SearchBooksAsync(
        string keyword, int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var query = _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(b =>
                b.Title.Contains(keyword) ||
                b.Author.Name.Contains(keyword));

        if (categoryId.HasValue)
            query = query.Where(b => b.CategoryId == categoryId.Value);

        if (minPrice.HasValue)
            query = query.Where(b => b.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(b => b.Price <= maxPrice.Value);

        return await query.ToListAsync();
    }

    public async Task<(IEnumerable<Book> Books, int TotalCount)> GetPagedAsync(int page, int pageSize)
    {
        var totalCount = await _context.Books.CountAsync();
        var books = await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .AsNoTracking()
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (books, totalCount);
    }
}
```

### Bước 7: Service Layer

```csharp
// Services/Interfaces/IBookService.cs
public interface IBookService
{
    Task<IEnumerable<BookResponseDto>> GetAllAsync();
    Task<BookResponseDto?> GetByIdAsync(int id);
    Task<BookResponseDto> CreateAsync(CreateBookDto dto);
    Task<BookResponseDto?> UpdateAsync(int id, UpdateBookDto dto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<BookResponseDto>> SearchAsync(string keyword, int? categoryId, decimal? minPrice, decimal? maxPrice);
}

// Services/BookService.cs
public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IMapper _mapper;

    public BookService(IBookRepository bookRepository, IMapper mapper)
    {
        _bookRepository = bookRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BookResponseDto>> GetAllAsync()
    {
        var books = await _bookRepository.GetBooksWithDetailsAsync();
        return _mapper.Map<IEnumerable<BookResponseDto>>(books);
    }

    public async Task<BookResponseDto?> GetByIdAsync(int id)
    {
        var book = await _bookRepository.GetBookWithDetailsAsync(id);
        return book is null ? null : _mapper.Map<BookResponseDto>(book);
    }

    public async Task<BookResponseDto> CreateAsync(CreateBookDto dto)
    {
        var book = _mapper.Map<Book>(dto);
        var created = await _bookRepository.CreateAsync(book);

        // Reload với navigation properties
        var bookWithDetails = await _bookRepository.GetBookWithDetailsAsync(created.Id);
        return _mapper.Map<BookResponseDto>(bookWithDetails!);
    }

    public async Task<BookResponseDto?> UpdateAsync(int id, UpdateBookDto dto)
    {
        var existing = await _bookRepository.GetByIdAsync(id);
        if (existing is null) return null;

        _mapper.Map(dto, existing);
        await _bookRepository.UpdateAsync(existing);

        var updated = await _bookRepository.GetBookWithDetailsAsync(id);
        return _mapper.Map<BookResponseDto>(updated!);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book is null) return false;

        await _bookRepository.DeleteAsync(book);
        return true;
    }

    public async Task<IEnumerable<BookResponseDto>> SearchAsync(
        string keyword, int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var books = await _bookRepository.SearchBooksAsync(keyword, categoryId, minPrice, maxPrice);
        return _mapper.Map<IEnumerable<BookResponseDto>>(books);
    }
}
```

---

## 6. Demo: Book Store Management API

### 6.1 Controllers — Tầng xử lý HTTP Request

```csharp
// Controllers/BooksController.cs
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
    [ProducesResponseType(typeof(IEnumerable<BookResponseDto>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var books = await _bookService.GetAllAsync();
        return Ok(books);
    }

    /// <summary>Lấy thông tin một cuốn sách theo ID</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(BookResponseDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _bookService.GetByIdAsync(id);
        if (book is null)
        {
            _logger.LogWarning("Book with ID {Id} not found", id);
            return NotFound(new { message = $"Không tìm thấy sách có ID = {id}" });
        }
        return Ok(book);
    }

    /// <summary>Tìm kiếm sách theo keyword, danh mục, giá</summary>
    [HttpGet("search")]
    [ProducesResponseType(typeof(IEnumerable<BookResponseDto>), 200)]
    public async Task<IActionResult> Search(
        [FromQuery] string? keyword,
        [FromQuery] int? categoryId,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice)
    {
        var books = await _bookService.SearchAsync(keyword ?? "", categoryId, minPrice, maxPrice);
        return Ok(books);
    }

    /// <summary>Tạo mới một cuốn sách (cần quyền Admin)</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(BookResponseDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> Create([FromBody] CreateBookDto dto)
    {
        var created = await _bookService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Cập nhật thông tin sách (cần quyền Admin)</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(BookResponseDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBookDto dto)
    {
        var updated = await _bookService.UpdateAsync(id, dto);
        if (updated is null)
            return NotFound(new { message = $"Không tìm thấy sách có ID = {id}" });

        return Ok(updated);
    }

    /// <summary>Xóa một cuốn sách (cần quyền Admin)</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _bookService.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = $"Không tìm thấy sách có ID = {id}" });

        return NoContent();
    }
}
```

### 6.2 AutoMapper Profile

```csharp
// Mappings/BookProfile.cs
using AutoMapper;

public class BookProfile : Profile
{
    public BookProfile()
    {
        // Book → BookResponseDto
        CreateMap<Book, BookResponseDto>()
            .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.Name))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));

        // CreateBookDto → Book
        CreateMap<CreateBookDto, Book>();

        // UpdateBookDto → Book (chỉ cập nhật field không null)
        CreateMap<UpdateBookDto, Book>()
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

        // Author & Category mappings
        CreateMap<Author, AuthorResponseDto>();
        CreateMap<CreateAuthorDto, Author>();
        CreateMap<Category, CategoryResponseDto>();
        CreateMap<CreateCategoryDto, Category>();
    }
}
```

### 6.3 Global Exception Middleware

Xử lý tập trung tất cả exception, trả về response chuẩn JSON thay vì HTML error page.

```csharp
// Middleware/ExceptionMiddleware.cs
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message) = ex switch
        {
            ArgumentException => (400, ex.Message),
            UnauthorizedAccessException => (401, "Bạn không có quyền thực hiện thao tác này"),
            KeyNotFoundException => (404, ex.Message),
            _ => (500, "Đã có lỗi xảy ra phía server. Vui lòng thử lại sau.")
        };

        context.Response.StatusCode = statusCode;

        var response = new
        {
            statusCode,
            message,
            timestamp = DateTime.UtcNow
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}
```

### 6.4 Pagination Helper

```csharp
// Helpers/PagedResult.cs
public class PagedResult<T>
{
    public IEnumerable<T> Data { get; set; } = Enumerable.Empty<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}

// Cách dùng trong Controller
[HttpGet("paged")]
public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
{
    if (pageSize > 50) pageSize = 50;  // giới hạn tối đa
    var (books, totalCount) = await _bookRepository.GetPagedAsync(page, pageSize);

    var result = new PagedResult<BookResponseDto>
    {
        Data = _mapper.Map<IEnumerable<BookResponseDto>>(books),
        Page = page,
        PageSize = pageSize,
        TotalCount = totalCount
    };

    return Ok(result);
}
```

**Response JSON trả về:**

```json
{
  "data": [
    { "id": 1, "title": "Clean Code", "price": 250000, "authorName": "Robert C. Martin" },
    { "id": 2, "title": "Design Patterns", "price": 320000, "authorName": "Gang of Four" }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 42,
  "totalPages": 5,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

---

## 7. Bảo mật với JWT Authentication

### 7.1 JWT là gì?

**JWT** (JSON Web Token) là một chuỗi token mã hóa gồm 3 phần, phân cách bởi dấu `.`:

```
eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJ1c2VyMSIsInJvbGUiOiJBZG1pbiJ9.abc123xyz
    ^─── Header ───^  ^─────────── Payload ────────────────^  ^─Signature─^
```

- **Header:** Thuật toán mã hóa (HS256)
- **Payload:** Claims — thông tin user (id, email, role, thời hạn)
- **Signature:** Chữ ký đảm bảo token không bị giả mạo

### 7.2 Luồng xác thực JWT

```
1. Client gửi username/password → POST /api/auth/login
2. Server xác minh, tạo JWT token → trả về token
3. Client lưu token (localStorage / cookie)
4. Mọi request tiếp theo: gửi kèm token trong header
   Authorization: Bearer <token>
5. Server verify token → cho phép hoặc từ chối request
```

### 7.3 Triển khai Authentication

```csharp
// Services/AuthService.cs
public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<string?> LoginAsync(LoginDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == dto.Email);

        // Verify password hash
        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return null;

        return GenerateJwtToken(user);
    }

    public async Task<bool> RegisterAsync(RegisterDto dto)
    {
        // Kiểm tra email đã tồn tại chưa
        if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            throw new ArgumentException("Email đã được sử dụng");

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "User"
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return true;
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _config.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(int.Parse(jwtSettings["ExpiresInMinutes"]!)),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

// Controllers/AuthController.cs
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        await _authService.RegisterAsync(dto);
        return Ok(new { message = "Đăng ký thành công!" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var token = await _authService.LoginAsync(dto);
        if (token is null)
            return Unauthorized(new { message = "Email hoặc mật khẩu không đúng" });

        return Ok(new { token, expiresIn = 3600 });
    }
}
```

### 7.4 Cấu hình JWT trong Program.cs

```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency Injection
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(BookProfile));

// JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Book Store API",
        Version = "v1",
        Description = "API quản lý nhà sách"
    });

    // Thêm JWT vào Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Nhập JWT token vào đây (không cần prefix 'Bearer ')"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Book Store API v1"));
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

### Bước 8: Migration — Tạo database

```bash
# Tạo migration đầu tiên
dotnet ef migrations add InitialCreate

# Áp dụng migration lên database
dotnet ef database update

# Xem danh sách migrations
dotnet ef migrations list
```

---

## 8. Tài liệu hóa API với Swagger

**Swagger** (OpenAPI) tự động sinh tài liệu API tương tác từ code. Developer khác có thể test API trực tiếp trên trình duyệt mà không cần Postman.

```
Truy cập: https://localhost:7000/swagger
```

Swagger UI hiển thị:
- Tất cả endpoints (GET, POST, PUT, DELETE)
- Schema của Request Body và Response
- Ô nhập liệu để test thử API ngay trên trình duyệt
- Authentication (nhập JWT token)

**Thêm mô tả chi tiết bằng XML comments:**

```csharp
/// <summary>
/// Tạo mới một cuốn sách trong hệ thống
/// </summary>
/// <param name="dto">Thông tin cuốn sách cần tạo</param>
/// <returns>Thông tin cuốn sách vừa tạo</returns>
/// <response code="201">Tạo sách thành công</response>
/// <response code="400">Dữ liệu đầu vào không hợp lệ</response>
/// <response code="401">Chưa xác thực</response>
[HttpPost]
[ProducesResponseType(typeof(BookResponseDto), 201)]
public async Task<IActionResult> Create([FromBody] CreateBookDto dto) { ... }
```

---

## 9. Kiểm thử API

### 9.1 Test với Swagger UI

1. Mở `https://localhost:7000/swagger`
2. Click **"Authorize"** → nhập JWT token sau khi login
3. Chọn endpoint muốn test → Click **"Try it out"**
4. Điền dữ liệu → Click **"Execute"**
5. Xem Request URL, Response Code, và Response Body

### 9.2 Test với cURL

```bash
# 1. Đăng ký tài khoản
curl -X POST https://localhost:7000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","email":"admin@example.com","password":"Admin123!"}'

# 2. Đăng nhập lấy token
curl -X POST https://localhost:7000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@example.com","password":"Admin123!"}'
# Response: {"token":"eyJhbGci...", "expiresIn":3600}

# 3. Lấy danh sách sách (public)
curl https://localhost:7000/api/books

# 4. Tạo sách mới (cần token Admin)
curl -X POST https://localhost:7000/api/books \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer eyJhbGci..." \
  -d '{
    "title": "Clean Code",
    "price": 250000,
    "stock": 50,
    "publishedAt": "2008-08-01",
    "authorId": 1,
    "categoryId": 1
  }'

# 5. Tìm kiếm sách
curl "https://localhost:7000/api/books/search?keyword=clean&minPrice=100000&maxPrice=500000"

# 6. Lấy sách có phân trang
curl "https://localhost:7000/api/books/paged?page=1&pageSize=10"

# 7. Cập nhật sách
curl -X PUT https://localhost:7000/api/books/1 \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer eyJhbGci..." \
  -d '{"title":"Clean Code (Updated Edition)","price":280000}'

# 8. Xóa sách
curl -X DELETE https://localhost:7000/api/books/1 \
  -H "Authorization: Bearer eyJhbGci..."
```

### 9.3 Unit Test với xUnit

```csharp
// Tests/BookServiceTests.cs
public class BookServiceTests
{
    private readonly Mock<IBookRepository> _mockRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly BookService _service;

    public BookServiceTests()
    {
        _mockRepo = new Mock<IBookRepository>();
        _mockMapper = new Mock<IMapper>();
        _service = new BookService(_mockRepo.Object, _mockMapper.Object);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsBook()
    {
        // Arrange
        var book = new Book { Id = 1, Title = "Clean Code" };
        var dto = new BookResponseDto { Id = 1, Title = "Clean Code" };

        _mockRepo.Setup(r => r.GetBookWithDetailsAsync(1)).ReturnsAsync(book);
        _mockMapper.Setup(m => m.Map<BookResponseDto>(book)).Returns(dto);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Clean Code", result.Title);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetBookWithDetailsAsync(999)).ReturnsAsync((Book?)null);

        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_ExistingId_ReturnsTrue()
    {
        // Arrange
        var book = new Book { Id = 1, Title = "Test Book" };
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(book);

        // Act
        var result = await _service.DeleteAsync(1);

        // Assert
        Assert.True(result);
        _mockRepo.Verify(r => r.DeleteAsync(book), Times.Once);
    }
}
```

---

## 10. Khả năng ứng dụng thực tế

### 10.1 Các hệ thống thực tế sử dụng kiến trúc tương tự

| Lĩnh vực | Ứng dụng cụ thể |
|---|---|
| **Thương mại điện tử** | API sản phẩm, giỏ hàng, đơn hàng, thanh toán (Shopee, Tiki, Amazon) |
| **Y tế** | Hệ thống quản lý bệnh nhân, lịch khám, kết quả xét nghiệm |
| **Giáo dục** | Hệ thống LMS, quản lý điểm, đăng ký học phần (Coursera, Moodle) |
| **Tài chính** | API ngân hàng mở (Open Banking), quản lý giao dịch |
| **Logistics** | Theo dõi đơn hàng, quản lý kho, định tuyến vận chuyển |
| **IoT** | API nhận dữ liệu từ cảm biến, điều khiển thiết bị từ xa |
| **Mobile App** | Backend cho app iOS/Android (mobile app đều cần API) |

### 10.2 Tại sao ASP.NET Core là lựa chọn phổ biến trong doanh nghiệp?

**Stack thực tế tại các công ty Việt Nam và quốc tế:**

```
Frontend (React/Angular/Vue) ←→ ASP.NET Core Web API ←→ SQL Server/PostgreSQL
                                        ↓
                               Azure / AWS / GCP
```

- **Microsoft hỗ trợ dài hạn (LTS):** .NET được hỗ trợ ít nhất 3 năm mỗi phiên bản
- **Azure tích hợp native:** Deploy lên cloud nhanh, tích hợp Azure AD, Azure Service Bus
- **Hiệu năng:** Benchmark TechEmpower Round 22 — ASP.NET Core đứng top 5 toàn cầu
- **Ecosystem phong phú:** NuGet có hơn 300,000 packages

### 10.3 Mở rộng hệ thống

Với kiến trúc đã xây dựng, có thể dễ dàng mở rộng thêm:

```
BookStoreAPI (hiện tại)
│
├── 📦 SignalR             → Thông báo realtime (đơn hàng mới, tồn kho thấp)
├── 📦 Background Services → Gửi email, xử lý hàng đợi (Hangfire/Quartz)
├── 📦 Redis Cache         → Cache danh sách sách hot, giảm tải database
├── 📦 Azure Blob Storage  → Lưu ảnh bìa sách
├── 📦 Elasticsearch       → Tìm kiếm full-text nâng cao
└── 📦 gRPC                → Giao tiếp microservice nội bộ tốc độ cao
```

### 10.4 Chuyển sang Microservices

Khi hệ thống lớn lên, có thể tách thành microservices:

```
API Gateway (YARP / Nginx / Kong)
│
├── 🔵 Auth Service          → /api/auth/*
├── 🟢 Book Service          → /api/books/*
├── 🟡 Order Service         → /api/orders/*
├── 🔴 Payment Service       → /api/payments/*
└── 🟣 Notification Service  → Gửi email/SMS
```

Mỗi service là một ASP.NET Core Web API riêng biệt, giao tiếp qua HTTP hoặc Message Queue (RabbitMQ / Azure Service Bus).

---

## 11. Kết luận

### Những gì đã thực hiện được

| Hạng mục | Chi tiết |
|---|---|
| **Kiến trúc** | Layered Architecture (Controller → Service → Repository → Database) |
| **ORM** | Entity Framework Core với Code-First approach + Migrations |
| **Bảo mật** | JWT Authentication, BCrypt password hashing, Role-based Authorization |
| **API Design** | RESTful conventions, HTTP status codes chuẩn, Pagination |
| **Tài liệu** | Swagger/OpenAPI tích hợp, test trực tiếp trên trình duyệt |
| **Patterns** | Repository Pattern, Dependency Injection, DTO Pattern, Generic Repository |
| **Error Handling** | Global Exception Middleware, structured error response |
| **Testing** | Unit test với xUnit + Moq |

### Nguyên lý cốt lõi cần ghi nhớ

1. **Separation of Concerns** — Mỗi lớp chỉ làm một việc: Controller nhận request, Service xử lý logic, Repository truy cập data
2. **Dependency Inversion** — Phụ thuộc vào interface, không phụ thuộc vào implementation cụ thể
3. **Stateless** — Mỗi request tự chứa đủ thông tin, không dựa vào server-side session
4. **Resource-based URL** — URL đặt tên theo resource (`/books`), không phải hành động (`/getBooks`)
5. **HTTP Methods đúng nghĩa** — GET chỉ đọc, POST tạo mới, PUT/PATCH cập nhật, DELETE xóa

### Công nghệ liên quan để học tiếp

```
Nền tảng hiện tại:
ASP.NET Core Web API + EF Core + JWT

→ Bước tiếp theo:
├── CQRS + MediatR (tách Command/Query)
├── FluentValidation (validation phức tạp)
├── Redis (caching)
├── Docker (containerization)
├── CI/CD với GitHub Actions
└── Microservices với Dapr
```

---

*Tài liệu được thực hiện bởi sinh viên trong khuôn khổ đồ án môn Phát triển ứng dụng Web.*  
*Công nghệ: ASP.NET Core 8, Entity Framework Core, JWT, Swagger/OpenAPI*

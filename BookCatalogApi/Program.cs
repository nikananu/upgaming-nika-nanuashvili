using BookCatalogApi.Models;

// ================================================
// Upgaming Tech Challenge — Book Catalog API
// Author: [Your Name]
// Description:
// This minimal API demonstrates a simple in-memory
// Book Catalog system built with ASP.NET Core.
// It includes CRUD operations, validation, and
// Swagger for visualization.
// ================================================

// ================================================
// Configure application and enable Swagger
// ================================================
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirect root URL to Swagger UI, but hide it from Swagger documentation
app.MapGet("/", () => Results.Redirect("/swagger"))
   .ExcludeFromDescription();

// ================================================
// In-Memory Data Store (mock database)
// ================================================
var _authors = new List<Author>
{
    new Author { ID = 1, Name = "Robert C. Martin" },
    new Author { ID = 2, Name = "Jeffrey Richter" }
};

var _books = new List<Book>
{
    new Book { ID = 1, Title = "Clean Code", AuthorID = 1, PublicationYear = 2008 },
    new Book { ID = 2, Title = "CLR via C#", AuthorID = 2, PublicationYear = 2012 },
    new Book { ID = 3, Title = "The Clean Coder", AuthorID = 1, PublicationYear = 2011 }
};

// ================================================
// API Endpoints
// ================================================

// ------------------------------------------------
// A. GET /api/books — Get all books with author names
// ------------------------------------------------
app.MapGet("/api/books", () =>
{
    // Combine book and author data to create DTOs
    var result = _books.Select(b =>
    {
        var author = _authors.FirstOrDefault(a => a.ID == b.AuthorID);
        return new BookDto
        {
            ID = b.ID,
            Title = b.Title,
            AuthorName = author?.Name ?? "Unknown",
            PublicationYear = b.PublicationYear
        };
    });

    return Results.Ok(result);
});

// ------------------------------------------------
// B. GET /api/authors/{id}/books — Get all books by a specific author
// ------------------------------------------------
app.MapGet("/api/authors/{id}/books", (int id) =>
{
    var author = _authors.FirstOrDefault(a => a.ID == id);
    if (author is null)
        return Results.NotFound($"Author with ID {id} not found.");

    var authorBooks = _books
        .Where(b => b.AuthorID == id)
        .Select(b => new BookDto
        {
            ID = b.ID,
            Title = b.Title,
            AuthorName = author.Name,
            PublicationYear = b.PublicationYear
        });

    return Results.Ok(authorBooks);
});

// ------------------------------------------------
// C. POST /api/books — Add a new book (with validation)
// ------------------------------------------------
app.MapPost("/api/books", (Book newBook) =>
{
    // Validate book title
    if (string.IsNullOrWhiteSpace(newBook.Title))
        return Results.BadRequest("Title cannot be empty.");

    // Validate publication year
    if (newBook.PublicationYear > DateTime.Now.Year)
        return Results.BadRequest("Publication year cannot be in the future.");

    // Validate author existence
    var author = _authors.FirstOrDefault(a => a.ID == newBook.AuthorID);
    if (author is null)
        return Results.BadRequest($"Author with ID {newBook.AuthorID} does not exist.");

    // Assign new ID and add to list
    newBook.ID = _books.Any() ? _books.Max(b => b.ID) + 1 : 1;
    _books.Add(newBook);

    // Map to DTO for response
    var createdBook = new BookDto
    {
        ID = newBook.ID,
        Title = newBook.Title,
        AuthorName = author.Name,
        PublicationYear = newBook.PublicationYear
    };

    return Results.Created($"/api/books/{newBook.ID}", createdBook);
});

/* 
------------------------------------------------
D. PUT /api/books/{id} — Update existing book
------------------------------------------------
Note:
Swagger shows 'id' twice (in path and body) because the Book model includes an ID property.
This duplication can confuse users. In this API, the route ID is the only one used, 
and the body ID is ignored. (Best practice: use an UpdateBookDto without ID.)
*/
app.MapPut("/api/books/{id}", (int id, Book updatedBook) =>
{
    // Find the existing book by ID
    var existingBook = _books.FirstOrDefault(b => b.ID == id);
    if (existingBook == null)
        return Results.NotFound($"Book with ID {id} not found.");

    // Validate title
    if (string.IsNullOrWhiteSpace(updatedBook.Title))
        return Results.BadRequest("Title cannot be empty.");

    // Validate publication year
    if (updatedBook.PublicationYear > DateTime.Now.Year)
        return Results.BadRequest("Publication year cannot be in the future.");

    // Validate author existence
    var authorExists = _authors.Any(a => a.ID == updatedBook.AuthorID);
    if (!authorExists)
        return Results.BadRequest($"Author with ID {updatedBook.AuthorID} does not exist.");

    // Apply updates
    existingBook.Title = updatedBook.Title;
    existingBook.AuthorID = updatedBook.AuthorID;
    existingBook.PublicationYear = updatedBook.PublicationYear;

    // Return No Content (204)
    return Results.NoContent();
});

// ================================================
// Run the application
// ================================================
app.Run();

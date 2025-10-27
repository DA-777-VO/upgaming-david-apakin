using upgamingBookCatalog;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/api/books", () =>
{
    var books = ApiDb.GetBooks();
    var authors = ApiDb.GetAuthors();

    var bookDtos = books.Select(book => new BookDto
    {
        ID = book.ID,
        Title = book.Title,
        PublicationYear = book.PublicationYear,
        AuthorName = authors.FirstOrDefault(a => a.ID == book.AuthorID)?.Name ?? "Unknown"
    }).ToList();

    return bookDtos;
});

app.MapGet("/api/authors/{id}/books", (int id) =>
{
    // Validate ID is positive
    if (id <= 0)
    {
        return Results.BadRequest(new { message = "Author ID must be a positive integer" });
    }

    var books = ApiDb.GetBooks();
    var authors = ApiDb.GetAuthors();
    var author = authors.FirstOrDefault(a => a.ID == id);

    if (author == null)
    {
        return Results.NotFound(new { message = $"Author with ID {id} not found" });
    }

    var authorBooks = books
        .Where(book => book.AuthorID == id)
        .Select(book => new BookDto
        {
            ID = book.ID,
            Title = book.Title,
            PublicationYear = book.PublicationYear,
            AuthorName = author.Name
        })
        .ToList();

    return Results.Ok(authorBooks);
});

app.MapGet("/api/authors/{id}", (int id) =>
{
    // Validate ID is positive
    if (id <= 0)
    {
        return Results.BadRequest(new { message = "Author ID must be a positive integer" });
    }

    var authors = ApiDb.GetAuthors();
    var author = authors.FirstOrDefault(a => a.ID == id);

    if (author == null)
    {
        return Results.NotFound(new { message = $"Author with ID {id} not found" });
    }

    var books = ApiDb.GetBooks();
    var authorBooks = books.Where(b => b.AuthorID == id).ToList();

    var authorDetails = new AuthorDetailsDto
    {
        ID = author.ID,
        Name = author.Name,
        Books = authorBooks
    };

    return Results.Ok(authorDetails);
});

app.MapPost("/api/books", (Book newBook) =>
{
  
    if (string.IsNullOrWhiteSpace(newBook.Title))
    {
        return Results.BadRequest(new { message = "Title cannot be null or empty" });
    }

    // Validate Title length
    if (newBook.Title.Length > 255)
    {
        return Results.BadRequest(new { message = "Title cannot exceed 255 characters" });
    }

    // Validate PublicationYear range
    var currentYear = DateTime.Now.Year;
    if (newBook.PublicationYear > currentYear)
    {
        return Results.BadRequest(new { message = $"PublicationYear cannot be in the future. Current year is {currentYear}" });
    }

    if (newBook.PublicationYear < 1000)
    {
        return Results.BadRequest(new { message = "PublicationYear must be at least 1000" });
    }

    // Validate AuthorID is positive
    if (newBook.AuthorID <= 0)
    {
        return Results.BadRequest(new { message = "AuthorID must be a positive integer" });
    }

    // Validate Author exists
    var authors = ApiDb.GetAuthors();
    var authorExists = authors.Any(a => a.ID == newBook.AuthorID);

    if (!authorExists)
    {
        return Results.BadRequest(new { message = $"Author with ID {newBook.AuthorID} does not exist" });
    }

    var createdBook = ApiDb.AddBook(newBook);

    var bookDto = new BookDto
    {
        ID = createdBook.ID,
        Title = createdBook.Title,
        PublicationYear = createdBook.PublicationYear,
        AuthorName = authors.First(a => a.ID == createdBook.AuthorID).Name
    };

    return Results.Created($"/api/books/{createdBook.ID}", bookDto);
});

app.Run();
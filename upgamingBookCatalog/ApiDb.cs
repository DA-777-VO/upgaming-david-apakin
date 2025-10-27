namespace upgamingBookCatalog
{
    public static class ApiDb
    {
        private static List<Book> _books = new List<Book>
        {
            new Book
            { ID = 1, Title = "Clean Code", AuthorID = 1, PublicationYear = 2008
            },
            new Book
            { ID = 2, Title = "CLR via C#", AuthorID = 2, PublicationYear = 2012
            },
            new Book
            {
                ID = 3,
                Title = "The Clean Coder",
                AuthorID = 1,
                PublicationYear = 2011
            }
        };

        private static List<Author> _authors = new List<Author>
        {
             new Author { ID = 1, Name = "Robert C. Martin" },
             new Author { ID = 2, Name = "Jeffrey Richter" }
        };


        public static List<Author> GetAuthors() => _authors;
        public static List<Book> GetBooks() => _books;



        public static Book AddBook(Book book)
        {
            // Generate new ID: if books exist, take max ID + 1; otherwise start from 1
            book.ID = _books.Any() ? _books.Max(b => b.ID) + 1 : 1;
            _books.Add(book);
            return book;
        }

    };
}

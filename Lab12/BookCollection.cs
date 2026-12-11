delegate int BookComparison(Book a, Book b);
class BookCollection
{
    private readonly Book[] books;
    public BookCollection(Book[] books) { this.books = (Book[])books.Clone(); }
    public void Sort(BookComparison comparison)
    {
        for (int i = 0; i < books.Length - 1; i++)
            for (int j = 0; j < books.Length - i - 1; j++)
                if (comparison(books[j], books[j + 1]) > 0)
                    (books[j], books[j + 1]) = (books[j + 1], books[j]);
    }
    public void Print() { foreach (Book book in books) Console.WriteLine(book); }
    public static int ByTitle(Book a, Book b) { return string.Compare(a.Title, b.Title, StringComparison.CurrentCultureIgnoreCase); }
    public static int ByAuthor(Book a, Book b) { return string.Compare(a.Author, b.Author, StringComparison.CurrentCultureIgnoreCase); }
    public static int ByPublisher(Book a, Book b) { return string.Compare(a.Publisher, b.Publisher, StringComparison.CurrentCultureIgnoreCase); }
}

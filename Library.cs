using System.Linq;

public class Library
{
    public List<Book> books = new List<Book>();

    public void AddBook(Book book)
    {
        books.Add(book);
    }

    public void ShowBooks()
    {
        foreach (Book book in books)
        {
            Console.WriteLine($"{book.Id} -- {book.Title} -- {(book.Disponible ? "Available" : "Borrowed")}");
        }
    }

    public void SearchBook(int id)
    {
        Book? book = books.FirstOrDefault(book => book.Id == id);

        if(book != null)
        {
            Console.WriteLine($"{book.Id} -- {book.Title} -- {(book.Disponible ? "Available" : "Borrowed")}");
        }
        else
        {
            Console.WriteLine("Libro no encontrado");
        }
    }

    public void BorrowBook(int id)
    {
        Book? book = books.FirstOrDefault(book => book.Id == id);
        if (book != null && book.Disponible != false)
        {
            book.Disponible = false;
            Console.WriteLine("El libro " + book.Title + " se ha prestado correctamente.");
        }            
    }
    public void ReturnBook(int id)
    {
        Book? book = books.FirstOrDefault(book => book.Id == id);
        if (book != null && book.Disponible == false)
        {
            book.Disponible = true;
            Console.WriteLine("El libro " + book.Title + " se ha devuelto correctamente");
        }
        
    }
}

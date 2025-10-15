public class Program
{
    static void Main(string[] args)
    {
        Library library = new Library();
        library.AddBook(new Book { Id = 1, Title = "1984", Disponible = true });
        library.AddBook(new Book { Id = 2, Title = "To Kill a Mockingbird", Disponible = true });
        library.AddBook(new Book { Id = 3, Title = "The Great Gatsby", Disponible = true });
        library.AddBook(new Book { Id = 4, Title = "Moby Dick", Disponible = true });
        library.AddBook(new Book { Id = 5, Title = "Pride and Prejudice", Disponible = true });
        library.AddBook(new Book { Id = 6, Title = "The Catcher in the Rye", Disponible = true });

        

        bool running = true;

        while (running)
        {
            Console.WriteLine("1: Mostrar libros");
            Console.WriteLine("2: Buscar libro");
            Console.WriteLine("3: Prestar libro");
            Console.WriteLine("4: Devolver libro");
            Console.WriteLine("5: Salir");
            int id = 0;
            switch (Console.ReadLine())
            {
                case "1":
                    library.ShowBooks();
                    break;
                case "2":
                    Console.WriteLine("Introduce la id del libro: ");
                    if (int.TryParse(Console.ReadLine(), out id))
                    {
                        library.SearchBook(id);
                        
                    }
                    else
                    {
                        Console.WriteLine("Por favor introduce un número válido");
                    }
                    break;
                case "3":
                    Console.WriteLine("Introduce la id del libro: ");
                    if (int.TryParse(Console.ReadLine(), out id))
                    {
                        library.BorrowBook(id);
                        
                    }
                    else
                    {
                        Console.WriteLine("Por favor introduce un número válido");
                    }
                    break;
                case "4":
                    Console.WriteLine("Introduce la id del libro: ");
                    if (int.TryParse(Console.ReadLine(), out id))
                    {
                        library.ReturnBook(id);
                        
                    }
                    else
                    {
                        Console.WriteLine("Por favor introduce un número válido");
                    }
                    break;
                case "5":
                    running = false;
                    break;
                default:
                    running = false;
                    break;
            }
        }
    }
}
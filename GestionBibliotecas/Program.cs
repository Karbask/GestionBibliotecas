// Sistema de Gestión de Bibliotecas
using System;

class LibraryManager
{
    static readonly string[] books = new string[10];
    static readonly string[] borrowedBooks = new string[30]; // Máximo 10 libros prestados por 3 usuarios
    const int MAX_BORROWS = 3;

    static void Main()
    {
        while (true)
        {
            ShowMenu();
            
            string action = ReadInput();

            switch (action)
            {
                case "1":
                case "add":
                    AddBook();
                    break;
                case "2":
                case "remove":
                    RemoveBook();
                    break;
                case "3":
                case "search":
                    SearchBook();
                    break;
                case "4":
                case "borrow":
                    BorrowBook();
                    break;
                case "5":
                case "return":
                    ReturnBook();
                    break;
                case "6":
                case "show":
                    ShowBooks();
                    break;
                case "7":
                case "myborrows":
                    ShowMyBorrows();
                    break;
                case "8":
                case "exit":
                    Console.WriteLine("¡Hasta luego!");
                    return;
                default:
                    Console.WriteLine("Opción inválida. Intente de nuevo.");
                    break;
            }
        }
    }

// Método para leer la entrada del usuario de forma segura
    static string ReadInput()
    {
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

// Método para añadir un libro
    static void AddBook()
    {
        if (IsLibraryFull())
        {
            Console.WriteLine("La biblioteca está llena. No se pueden añadir más libros.");
            return;
        }

        Console.WriteLine("Introduzca el título del libro a añadir:");
        string newBook = ReadInput().ToLower();

        if (string.IsNullOrWhiteSpace(newBook))
        {
            Console.WriteLine("El título no puede estar vacío.");
            return;
        }

        for (int i = 0; i < books.Length; i++)
        {
            if (string.IsNullOrEmpty(books[i]))
            {
                books[i] = newBook;
                Console.WriteLine($"✓ Libro '{newBook}' añadido con éxito.");
                return;
            }
        }
    }

// Método para eliminar un libro
    static void RemoveBook()
    {
        if (IsLibraryEmpty())
        {
            Console.WriteLine("La biblioteca está vacía. No hay libros para eliminar.");
            return;
        }

        Console.WriteLine("Introduzca el título del libro a eliminar:");
        string removeBook = ReadInput().ToLower();

        for (int i = 0; i < books.Length; i++)
        {
            if (books[i] == removeBook)
            {
                books[i] = string.Empty;
                Console.WriteLine($"✓ Libro '{removeBook}' eliminado exitosamente.");
                return;
            }
        }

        Console.WriteLine("Libro no encontrado.");
    }

// Método para buscar un libro
    static void SearchBook()
    {
        Console.WriteLine("Introduzca el título del libro a buscar:");
        string searchTitle = ReadInput().ToLower();

        if (string.IsNullOrWhiteSpace(searchTitle))
        {
            Console.WriteLine("El título no puede estar vacío.");
            return;
        }

        foreach (var book in books)
        {
            if (!string.IsNullOrEmpty(book) && book.Contains(searchTitle))
            {
                Console.WriteLine($"✓ Libro encontrado: '{book}' - DISPONIBLE");
                return;
            }
        }

        Console.WriteLine($"✗ El libro '{searchTitle}' no está en la colección.");
    }

// Método para prestar un libro
    static void BorrowBook()
    {
        Console.WriteLine("Introduzca su nombre de usuario:");
        string username = ReadInput().ToLower();

        if (string.IsNullOrWhiteSpace(username))
        {
            Console.WriteLine("El nombre de usuario no puede estar vacío.");
            return;
        }

        // Contar cuántos libros ha tomado prestados este usuario
        int borrowCount = CountUserBorrows(username);

        if (borrowCount >= MAX_BORROWS)
        {
            Console.WriteLine($"✗ Ha alcanzado el límite de {MAX_BORROWS} libros prestados. Debe devolver uno para prestar otro.");
            return;
        }

        Console.WriteLine("Introduzca el título del libro a prestar:");
        string borrowTitle = ReadInput().ToLower();

        if (string.IsNullOrWhiteSpace(borrowTitle))
        {
            Console.WriteLine("El título no puede estar vacío.");
            return;
        }

        for (int i = 0; i < books.Length; i++)
        {
            if (!string.IsNullOrEmpty(books[i]) && books[i] == borrowTitle)
            {
                // Agregar a los libros prestados
                string borrowRecord = username + "|" + books[i];
                for (int j = 0; j < borrowedBooks.Length; j++)
                {
                    if (string.IsNullOrEmpty(borrowedBooks[j]))
                    {
                        borrowedBooks[j] = borrowRecord;
                        books[i] = string.Empty;
                        Console.WriteLine($"✓ Libro '{borrowTitle}' prestado a {username}.");
                        Console.WriteLine($"  Préstamos actuales: {borrowCount + 1}/{MAX_BORROWS}");
                        return;
                    }
                }
                Console.WriteLine("✗ Error: No se puede registrar el préstamo.");
                return;
            }
        }

        Console.WriteLine($"✗ El libro '{borrowTitle}' no está disponible.");
    }

// Método para devolver un libro
    static void ReturnBook()
    {
        Console.WriteLine("Introduzca su nombre de usuario:");
        string username = ReadInput().ToLower();

        if (string.IsNullOrWhiteSpace(username))
        {
            Console.WriteLine("El nombre de usuario no puede estar vacío.");
            return;
        }

        // Obtener los libros prestados del usuario
        string[] userBooks = GetUserBooks(username);
        int userBookCount = 0;

        for (int i = 0; i < userBooks.Length; i++)
        {
            if (!string.IsNullOrEmpty(userBooks[i]))
                userBookCount++;
        }

        if (userBookCount == 0)
        {
            Console.WriteLine($"✗ {username} no tiene libros prestados.");
            return;
        }

        Console.WriteLine("Sus libros prestados:");
        int displayCount = 0;
        for (int i = 0; i < userBooks.Length; i++)
        {
            if (!string.IsNullOrEmpty(userBooks[i]))
            {
                Console.WriteLine($"  {++displayCount}. {userBooks[i]}");
            }
        }

        Console.WriteLine("Introduzca el número del libro a devolver:");
        string input = ReadInput();
        
        if (int.TryParse(input, out int bookIndex) && bookIndex > 0 && bookIndex <= userBookCount)
        {
            // Encontrar y devolver el libro
            int count = 0;
            for (int i = 0; i < borrowedBooks.Length; i++)
            {
                if (!string.IsNullOrEmpty(borrowedBooks[i]))
                {
                    string[] parts = borrowedBooks[i].Split('|');
                    if (parts.Length == 2 && parts[0] == username)
                    {
                        count++;
                        if (count == bookIndex)
                        {
                            string returnedBook = parts[1];
                            
                            // Devolver a los libros disponibles
                            for (int j = 0; j < books.Length; j++)
                            {
                                if (string.IsNullOrEmpty(books[j]))
                                {
                                    books[j] = returnedBook;
                                    borrowedBooks[i] = string.Empty;
                                    int remainingBorrows = CountUserBorrows(username);
                                    Console.WriteLine($"✓ Libro '{returnedBook}' devuelto exitosamente.");
                                    Console.WriteLine($"  Préstamos restantes: {remainingBorrows}/{MAX_BORROWS}");
                                    return;
                                }
                            }
                            Console.WriteLine("✗ Error: La biblioteca está llena, no se pudo registrar la devolución.");
                            return;
                        }
                    }
                }
            }
        }
        else
        {
            Console.WriteLine("Número de libro inválido.");
        }
    }

// Método para mostrar los libros prestados por un usuario
    static void ShowMyBorrows()
    {
        Console.WriteLine("Introduzca su nombre de usuario:");
        string username = ReadInput().ToLower();

        if (string.IsNullOrWhiteSpace(username))
        {
            Console.WriteLine("El nombre de usuario no puede estar vacío.");
            return;
        }

        string[] userBooks = GetUserBooks(username);
        int count = 0;

        for (int i = 0; i < userBooks.Length; i++)
        {
            if (!string.IsNullOrEmpty(userBooks[i]))
                count++;
        }

        if (count == 0)
        {
            Console.WriteLine($"{username} no tiene libros prestados.");
            return;
        }

        Console.WriteLine($"\nLibros prestados de {username}:");
        int displayCount = 0;
        for (int i = 0; i < userBooks.Length; i++)
        {
            if (!string.IsNullOrEmpty(userBooks[i]))
            {
                Console.WriteLine($"  • {userBooks[i]}");
                displayCount++;
            }
        }
        Console.WriteLine($"Total: {displayCount}/{MAX_BORROWS}");
    }

// Método para contar cuántos libros ha tomado prestados un usuario
    static int CountUserBorrows(string username)
    {
        int count = 0;
        for (int i = 0; i < borrowedBooks.Length; i++)
        {
            if (!string.IsNullOrEmpty(borrowedBooks[i]))
            {
                string[] parts = borrowedBooks[i].Split('|');
                if (parts.Length == 2 && parts[0] == username)
                {
                    count++;
                }
            }
        }
        return count;
    }

// Método para obtener los libros prestados por un usuario
    static string[] GetUserBooks(string username)
    {
        string[] userBooks = new string[MAX_BORROWS];
        int index = 0;

        for (int i = 0; i < borrowedBooks.Length; i++)
        {
            if (!string.IsNullOrEmpty(borrowedBooks[i]))
            {
                string[] parts = borrowedBooks[i].Split('|');
                if (parts.Length == 2 && parts[0] == username)
                {
                    if (index < userBooks.Length)
                    {
                        userBooks[index++] = parts[1];
                    }
                }
            }
        }
        return userBooks;
    }

// Método para verificar si la biblioteca está llena
    static bool IsLibraryFull()
    {
        foreach (var book in books)
        {
            if (string.IsNullOrEmpty(book))
            {
                return false;
            }
        }
        return true;
    }

// Método para verificar si la biblioteca está vacía
    static bool IsLibraryEmpty()
    {
        foreach (var book in books)
        {
            if (!string.IsNullOrEmpty(book))
            {
                return false;
            }
        }
        return true;
    }

// Método para mostrar los libros disponibles
    static void ShowBooks()
    {
        Console.WriteLine("\n========== LIBROS DISPONIBLES ==========");

        bool anyBook = false;
        int count = 0;
        foreach (var book in books)
        {
            if (!string.IsNullOrEmpty(book))
            {
                Console.WriteLine($"  {++count}. {book}");
                anyBook = true;
            }
        }

        if (!anyBook)
        {
            Console.WriteLine("  La biblioteca está vacía.");
        }
        else
        {
            Console.WriteLine($"Total: {count} libro(s) disponible(s)");
        }
    }

// Método para mostrar el menú principal
    static void ShowMenu()
    {
        Console.WriteLine("\n========== MENÚ PRINCIPAL ==========");
        Console.WriteLine("1. Añadir libro (add)");
        Console.WriteLine("2. Eliminar libro (remove)");
        Console.WriteLine("3. Buscar libro (search)");
        Console.WriteLine("4. Prestar libro (borrow)");
        Console.WriteLine("5. Devolver libro (return)");
        Console.WriteLine("6. Mostrar libros disponibles (show)");
        Console.WriteLine("7. Mostrar mis préstamos (myborrows)");
        Console.WriteLine("8. Salir (exit)");
        Console.WriteLine("====================================");
        Console.WriteLine("Seleccione una opción:");
    }
}
